namespace Chat.Application.Interfaces.Services;

public interface IEncryptionService
{
    (string cipherText, string iv) Encrypt(string plainText);
    string Decrypt(string cipherText, string iv);
}