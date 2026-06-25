using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using System.IO;
using System.Reflection.Metadata;
using System.Threading.Tasks;

namespace FileIngestionService;

public class FileIngestionFunction(ILogger<FileIngestionFunction> logger)
{
    [Function(nameof(FileIngestionFunction))]
    public async Task Run([BlobTrigger("incoming/{name}", Connection = "AzureWebJobsStorage")] Stream stream, string name)
    {
        using var blobStreamReader = new StreamReader(stream);
        var content = await blobStreamReader.ReadToEndAsync();
        logger.LogInformation("C# Blob trigger function Processed blob\n Name: {name} \n Data: {content}", name, content.Length);
        logger.LogInformation("ceci est un message du service FileIngestionFunction");
    }
}