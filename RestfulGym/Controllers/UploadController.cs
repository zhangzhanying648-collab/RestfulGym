using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Microsoft.AspNetCore.Mvc;

namespace RestfulGym.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UploadController:ControllerBase
{
    // private readonly ILogger<UploadController> _logger;
    private readonly BlobServiceClient _blobServiceClient;
    private const string ContainerName = "images";

    public UploadController(BlobServiceClient blobServiceClient)
    {
        _blobServiceClient = blobServiceClient;
    }

    [HttpPost("image")]
    public async Task<IActionResult> UploadImage(IFormFile file)
    {
        if (file == null || file.Length == 0)
        {
            return BadRequest("no file");
        }

        var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif"};
        var extension = Path.GetExtension(file.FileName).ToLower();

        if (!allowedExtensions.Contains(extension))
        {
            return BadRequest("only support jpg png gif");
        }

        try
        {
            var containerClient = _blobServiceClient.GetBlobContainerClient(ContainerName);
            
            var blobName=$"{Guid.NewGuid()}{extension}";
            var blobClient = containerClient.GetBlobClient(blobName);
            
            using var stream = file.OpenReadStream();
            var blobHttpHeader= new BlobHttpHeaders {ContentType = file.ContentType };
            
            await blobClient.UploadAsync(stream, new BlobUploadOptions{ HttpHeaders = blobHttpHeader});
            
            string imageUrl=blobClient.Uri.ToString();
            
            return Ok(new {Url=imageUrl, Message="image upload success!"});

        }
        catch (Exception ex)
        {
            return StatusCode(500, $"server error: {ex.Message}");
        }
        
        

    }
    
    
    
}