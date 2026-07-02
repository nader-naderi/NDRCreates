using System;
using System.IO;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Logging;
using NDRCreates.Models.Entities;
using NDRCreates.Models.ViewModels;
using NDRCreates.Repositories;

namespace NDRCreates.Services.FileUploadService
{
    public class UnityPackageService(
        ILogger<UnityPackageService> _logger,
        IUnityPackageRepository _packageRepository,
        IWebHostEnvironment _webHostEnvironment) : IUnityPackageService
    {
        public async Task<IEnumerable<UnityPackage>> GetAllPackages()
        {
            try
            {
                return await _packageRepository.GetAllPackages();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while fetching all packages.");
                throw;
            }
        }

        public async Task<IEnumerable<UnityPackage>> GetAllPackagesByUserId(string userId)
        {
            if (string.IsNullOrEmpty(userId))
            {
                throw new ArgumentNullException(nameof(userId), "User ID cannot be null or empty.");
            }

            try
            {
                return await _packageRepository.GetAllPackagesByUserId(userId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while fetching packages for user {UserId}.", userId);
                throw;
            }
        }

        public async Task<UnityPackage> GetPackageById(int id)
        {
            if (id <= 0)
            {
                throw new ArgumentException("Package ID must be a positive integer.");
            }

            try
            {
                return await _packageRepository.GetPackageById(id);
            }
            catch (NotFoundException ex)
            {
                _logger.LogWarning(ex, "Package not found with ID {PackageId}.", id);
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while fetching a package with ID {PackageId}.", id);
                throw;
            }
        }

        public async Task<UnityPackage> AddPackage(UnityPackage package)
        {
            if (package == null)
            {
                throw new ArgumentNullException(nameof(package), "Package object cannot be null.");
            }

            try
            {
                return await _packageRepository.AddPackage(package);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while adding a new package.");
                throw;
            }
        }

        public async Task<UnityPackage> UpdatePackageAsync(EditPackageViewModel viewModel)
        {
            var unityPackage = await _packageRepository.GetPackageById(viewModel.Id);

            unityPackage.Title = viewModel.Title;
            unityPackage.Description = viewModel.Description;

            if (viewModel.ThumbnailFile != null)
            {
                string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "uploads/thumbnails");
                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                string uniqueFileName = Guid.NewGuid().ToString() + "_" + viewModel.ThumbnailFile.FileName;
                string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await viewModel.ThumbnailFile.CopyToAsync(fileStream);
                }

                unityPackage.ThumbnailPath = "/uploads/thumbnails/" + uniqueFileName;
            }

            if (viewModel.PackageFile != null)
            {
                string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "uploads/packages");
                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                string uniqueFileName = Guid.NewGuid().ToString() + "_" + viewModel.PackageFile.FileName;
                string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await viewModel.PackageFile.CopyToAsync(fileStream);
                }

                unityPackage.FilePath = "/uploads/packages/" + uniqueFileName;
            }

            return await _packageRepository.UpdatePackage(unityPackage.Id, unityPackage);
        }

        public async Task IncrementDownloadCountAsync(int id)
        {
            var package = await _packageRepository.GetPackageById(id);
            package.DownloadCount++;
            await _packageRepository.UpdatePackage(id, package);
        }

        public async Task DeletePackage(int id)
        {
            if (id <= 0)
            {
                throw new ArgumentException("Package ID must be a positive integer.");
            }

            try
            {
                await _packageRepository.DeletePackage(id);
            }
            catch (NotFoundException ex)
            {
                _logger.LogWarning(ex, "Package not found with ID {PackageId}.", id);
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while deleting a package with ID {PackageId}.", id);
                throw;
            }
        }
    }
}
