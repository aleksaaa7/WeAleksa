using Chat.Application.DTOs.Media;
using Chat.Application.Exceptions;
using Chat.Application.Interfaces.Services;
using Chat.Domain.Enums;

namespace Chat.Application.Services;

public class MediaService
{
    private const string Bucket = "media";
    private const long MaxImageBytes = 10 * 1024 * 1024;
    private const long MaxAudioBytes = 5 * 1024 * 1024;

    private static readonly Dictionary<string, string> ImageTypes = new()
    {
        ["image/jpeg"] = ".jpg",
        ["image/png"] = ".png",
        ["image/webp"] = ".webp"
    };

    private static readonly Dictionary<string, string> AudioTypes = new()
    {
        ["audio/webm"] = ".webm",
        ["audio/mp4"] = ".m4a",
        ["audio/x-m4a"] = ".m4a",
        ["audio/mpeg"] = ".mp3",
        ["audio/ogg"] = ".ogg",
        ["audio/aac"] = ".aac"
    };

    private readonly IFileStorage _fileStorage;

    public MediaService(IFileStorage fileStorage)
    {
        _fileStorage = fileStorage;
    }

    public async Task<MediaUploadResponse> UploadAsync(
        Guid userId, Stream stream, string contentType, long length)
    {
  
        var type = contentType.Split(';')[0].Trim().ToLowerInvariant();

        MessageType messageType;
        string extension;
        long maxBytes;

        if (ImageTypes.TryGetValue(type, out var imageExt))
        {
            messageType = MessageType.Image;
            extension = imageExt;
            maxBytes = MaxImageBytes;
        }
        else if (AudioTypes.TryGetValue(type, out var audioExt))
        {
            messageType = MessageType.Audio;
            extension = audioExt;
            maxBytes = MaxAudioBytes;
        }
        else
        {
            throw new ValidationException("This file type is not allowed");
        }

        if (length <= 0)
            throw new ValidationException("The file is empty");

        if (length > maxBytes)
            throw new ValidationException(
                $"File is too large (max {maxBytes / 1024 / 1024} MB)");

        var fileName = $"{userId}/{Guid.NewGuid():N}{extension}";
        await _fileStorage.UploadAsync(stream, fileName, type, Bucket);

        return new MediaUploadResponse { MediaId = fileName, Type = messageType };
    }
}