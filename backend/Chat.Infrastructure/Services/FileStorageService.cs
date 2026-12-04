using Chat.Application.Interfaces.Services;
using Microsoft.Extensions.Configuration;
using Supabase;

namespace Chat.Infrastructure.Services;

public class FileStorageService : IFileStorage
{
    private readonly Client _supabase;

    public FileStorageService(Client supabase)
    {
        _supabase = supabase;
    }

    public async Task<string> UploadAsync(Stream fileStream, string fileName, string contentType, string bucketName)
    {
        using var memoryStream = new MemoryStream();
        await fileStream.CopyToAsync(memoryStream);
        var bytes = memoryStream.ToArray();

        await _supabase.Storage
            .From(bucketName)
            .Upload(
                bytes,
                fileName,
                new Supabase.Storage.FileOptions
                {
                    ContentType = contentType,
                    Upsert = false
                },
                inferContentType: false);

        return fileName;
    }

    public async Task<string> GetSignedUrlAsync(string fileName, string bucketName, int expiresInSeconds)
    {
        var url = await _supabase.Storage
            .From(bucketName)
            .CreateSignedUrl(fileName, expiresInSeconds);

        return url;
    }

    public async Task DeleteAsync(string fileName, string bucketName)
    {
        await _supabase.Storage
            .From(bucketName)
            .Remove(new List<string> { fileName });
    }
}