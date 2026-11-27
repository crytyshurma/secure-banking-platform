using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Azure.Storage.Sas;

namespace BankingApp.Api.Services;

// Saves KYC files in Azure Blob Storage and creates short-lived links to view them.
// Locally this talks to Azurite (the Blob Storage emulator); on Azure, to a real storage account.
// The methods are "virtual" so tests can replace them with a fake that stores nothing.
public class BlobService
{
    private readonly BlobContainerClient _container;

    public BlobService(IConfiguration config)
    {
        var connectionString = config["BlobStorage:ConnectionString"];
        var containerName = config["BlobStorage:ContainerName"] ?? "kyc-documents";
        _container = new BlobContainerClient(connectionString, containerName);
    }

    // Uploads the file under a random name (never the customer's file name) and returns that name.
    public virtual async Task<string> UploadAsync(Stream content, string extension, string contentType)
    {
        // The container is private: files can only be read through a link from GetReadUrl.
        await _container.CreateIfNotExistsAsync(PublicAccessType.None);

        var blobName = $"{Guid.NewGuid()}{extension}";
        await _container.GetBlobClient(blobName).UploadAsync(content,
            new BlobUploadOptions { HttpHeaders = new BlobHttpHeaders { ContentType = contentType } });

        return blobName;
    }

    // A read-only link that stops working after 5 minutes.
    public virtual string GetReadUrl(string blobName)
    {
        var blob = _container.GetBlobClient(blobName);
        return blob.GenerateSasUri(BlobSasPermissions.Read, DateTimeOffset.UtcNow.AddMinutes(5)).ToString();
    }
}
