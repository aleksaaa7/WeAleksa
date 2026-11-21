namespace Chat.Application.Interfaces.Services;

public interface IFileStorage
{
    Task<string> UploadAsync(
        Stream fileStream,
        string fileName,
        string contentType,
        string bucketName);

    Task<string> GetSignedUrlAsync(
        string fileName,
        string bucketName,
        int expiresInSeconds);

    Task DeleteAsync(string fileName, string bucketName);
}