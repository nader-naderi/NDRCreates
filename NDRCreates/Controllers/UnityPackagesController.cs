using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NDRCreates.Models.DisplayModels;
using NDRCreates.Models.Entities;
using NDRCreates.Models.ViewModels;
using NDRCreates.Repositories;
using NDRCreates.Services.FileUploadService;
using System.IO;

namespace NDRCreates.Controllers
{
    public class UnityPackagesController(
        ILogger<UnityPackagesController> _logger,
        IUnityPackageService _packageService,
        IFileUploadService _fileUploadService,
        IWebHostEnvironment _hostingEnvironment,
        UserManager<BasicUser> _userManager)
        : Controller
    {
        // GET: UnityPackages
        public async Task<IActionResult> Index()
        {
            var packages = await _packageService.GetAllPackages();

            FeedDisplayModel model = new()
            {
                Packages = packages.ToList(),
            };

            return View(model);
        }

        // GET: UnityPackages/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var unityPackage = await _packageService.GetPackageById(id.Value);

            if (unityPackage == null)
            {
                return NotFound();
            }

            return View(unityPackage);
        }

        // GET: UnityPackages/Create
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
            => View();

        // POST: UnityPackages/Create
        [HttpPost, Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(UploadPackageViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                // Ensure only one package file is uploaded, as per the current model logic.
                var packageFile = model.PackageFiles.FirstOrDefault();
                if (packageFile == null)
                {
                    ModelState.AddModelError("PackageFiles", "You must upload a package file.");
                    return View(model);
                }

                // Ensure at least one thumbnail file is uploaded.
                var thumbnailFile = model.ThumbnailFiles.FirstOrDefault();
                if (thumbnailFile == null)
                {
                    ModelState.AddModelError("ThumbnailFiles", "You must upload at least one thumbnail image.");
                    return View(model);
                }

                // Use the new file upload service to save the files securely
                var packageFilePath = await _fileUploadService.SaveFileAsync(packageFile, "packages");
                var thumbnailFilePath = await _fileUploadService.SaveFileAsync(thumbnailFile, "thumbnails");

                var curUserId = _userManager.GetUserId(User);

                // Create a new UnityPackage object
                UnityPackage newPackage = new()
                {
                    Title = model.Title,
                    Description = model.Description,
                    FilePath = packageFilePath,
                    ThumbnailPath = thumbnailFilePath,
                    UploadDate = DateTime.Now,
                    Version = model.Version,
                    UserId = curUserId,
                    DownloadCount = 0 // Initialize download count
                };

                await _packageService.AddPackage(newPackage);

                return RedirectToAction(nameof(Index), "UnityPackages");
            }
            catch (ArgumentException ex)
            {
                _logger.LogError(ex, "Invalid file uploaded.");
                ModelState.AddModelError("", ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred during package creation.");
                ModelState.AddModelError("", "An unexpected error occurred. Please try again.");
            }

            return View(model);
        }

        // GET: UnityPackages/Edit/5
        // This is the action method that retrieves the data to populate the edit form.
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var unityPackage = await _packageService.GetPackageById(id.Value);
            if (unityPackage == null)
            {
                return NotFound();
            }

            // Map entity to view model for the form
            var viewModel = new EditPackageViewModel
            {
                Id = unityPackage.Id,
                Title = unityPackage.Title,
                Description = unityPackage.Description
            };

            return View(viewModel);
        }

        // POST: UnityPackages/Edit/5
        // This action method handles the form submission and updates the database record.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Title,Description,ThumbnailFile,PackageFile")] EditPackageViewModel viewModel)
        {
            if (id != viewModel.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    await _packageService.UpdatePackageAsync(viewModel);
                }
                catch (DbUpdateConcurrencyException)
                {
                    return NotFound();
                }
                catch (NotFoundException)
                {
                    return NotFound();
                }

                return RedirectToAction(nameof(Index));
            }

            return View(viewModel);
        }


        [Authorize(Roles = "Admin")]
        // GET: UnityPackages/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var unityPackage = await _packageService.GetPackageById(id.Value);

            if (unityPackage == null)
            {
                return NotFound();
            }

            return View(unityPackage);
        }

        // POST: UnityPackages/Delete/5
        [HttpPost, Authorize(Roles = "Admin")]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _packageService.DeletePackage(id);
            return RedirectToAction(nameof(Index), "UnityPackages");
        }

        [HttpGet]
        public async Task<IActionResult> DownloadAsync(int id)
        {
            var package = await _packageService.GetPackageById(id);

            if (package == null)
            {
                return NotFound("Package not found");
            }

            var filePath = Path.Combine(_hostingEnvironment.WebRootPath, package.FilePath.TrimStart('/'));

            if (!System.IO.File.Exists(filePath))
            {
                _logger.LogWarning("File not found for package ID {PackageId} at path: {FilePath}", id, filePath);
                return NotFound("File does not exist");
            }

            // Prepare the file for download
            var memoryStream = new MemoryStream();
            await using (var stream = new FileStream(filePath, FileMode.Open))
            {
                await stream.CopyToAsync(memoryStream);
            }

            memoryStream.Position = 0;
            await _packageService.IncrementDownloadCountAsync(id);
            return File(memoryStream, "application/octet-stream", Path.GetFileName(package.FilePath));
        }
    }
}
