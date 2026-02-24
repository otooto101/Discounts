namespace Application.Interfaces
{
    public interface IFileStorageService
    {
        Task<string> SaveFileAsync(Stream fileStream, string fileName, string folderName, CancellationToken ct = default);
        void DeleteFile(string fileName, string folderName);
    }
}
