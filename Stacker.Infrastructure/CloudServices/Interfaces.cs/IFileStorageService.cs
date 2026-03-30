namespace Stacker.Infrastructure.CloudServices.Interfaces;

public interface IFileStorageService
{
    void UploadFile(byte[] content, string fileName);
}
