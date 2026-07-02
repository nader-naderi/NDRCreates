using NDRCreates.Models.Entities;
using NDRCreates.Models.ViewModels;

namespace NDRCreates.Services.FileUploadService
{
    public interface IUnityPackageService
    {
        Task<IEnumerable<UnityPackage>> GetAllPackages();
        Task<IEnumerable<UnityPackage>> GetAllPackagesByUserId(string id);
        Task<UnityPackage> GetPackageById(int id);
        Task<UnityPackage> AddPackage(UnityPackage package);
        Task<UnityPackage> UpdatePackageAsync(EditPackageViewModel viewModel);
        Task IncrementDownloadCountAsync(int id);
        Task DeletePackage(int id);
    }
}
