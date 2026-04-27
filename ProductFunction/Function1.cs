using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;
using System.Diagnostics.Eventing.Reader;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Web;

namespace ProductFunction;

public class Function1
{
    private readonly ILogger<Function1> _logger;

    public Function1(ILogger<Function1> logger)
    {
        _logger = logger;
    }

    //[Function("Welcome")]
    //public IActionResult Run([HttpTrigger(AuthorizationLevel.Anonymous, "get", "post")] HttpRequest req)
    //{
    //    _logger.LogInformation("C# HTTP trigger function processed a request.");
    //    return new OkObjectResult("Welcome to Azure Product Functions!");
    //}

    [Function("ProductFunc")]
    public IActionResult Run([HttpTrigger(AuthorizationLevel.Anonymous, "get", "post")] HttpRequestData req)
    {
        _logger.LogInformation("Extracting Product Data");
        var prodid=req.Query["ProductID"]??"";
        var prodname = req.Query["ProductName"]??"";
        var price = req.Query["Price"]??"";
        _logger.LogInformation($"Product ID:{prodid}");
        _logger.LogInformation($"Product Name:{prodname}");
        _logger.LogInformation($"Price:{price}");
        if (prodid == "" || prodname == "" || price == "")
        {
            return new OkObjectResult("Missing Product Data Plase Check");
        }
        else
        {
            var obj = new {
                ProductID=prodid,
                ProductName=prodname,
                Price=price
            };

            var jobj = JsonSerializer.Serialize(obj);

            return new OkObjectResult(jobj);
        }
    }
}