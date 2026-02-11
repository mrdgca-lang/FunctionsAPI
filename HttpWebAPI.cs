using FunctionsAPI.Models.School;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;
using System.Net;
using Newtonsoft.Json;

namespace Bcit.Function;

public class HttpWebAPI
{
    private readonly ILogger<HttpWebAPI> _logger;

    private readonly SchoolContext _context;

    public HttpWebAPI(ILogger<HttpWebAPI> logger, SchoolContext context)
    {
        _logger = logger;
        _context = context;
    }

    [Function("HttpWebAPI")]
    public IActionResult Run([HttpTrigger(AuthorizationLevel.Anonymous, "get", "post")] HttpRequest req)
    {
        _logger.LogInformation("C# HTTP trigger function processed a request.");
        return new OkObjectResult("Welcome to Azure Functions!");
    }

    [Function("GetStudents")]
    public async Task<HttpResponseData> GetStudents([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "students")] HttpRequestData req)
    {
        _logger.LogInformation("C# HTTP GET/posts trigger function processed a request in GetStudents().");

        var students = await _context.Students.ToArrayAsync();

        var response = req.CreateResponse(HttpStatusCode.OK);
        response.Headers.Add("Content-Type", "application/json");

        await response.WriteStringAsync(JsonConvert.SerializeObject(students));

        return response;
    }

}