using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Shortly.Application.DTOs;
using Shortly.Application.Interfaces;
using System.IO;
using System.Xml.Serialization;

namespace Shortly.Endpoints;

public static class LinkApiEndpoint
{
    public static void MapLinkApi(this WebApplication app)
    {
        var group = app.MapGroup("/api");

        group.MapPost("/urls", async (HttpContext context, ILinkService linkService) =>
        {
            CreateUrlRequest? request = null;
            if (context.Request.HasJsonContentType())
            {
                request = await context.Request.ReadFromJsonAsync<CreateUrlRequest>();
            }
            else if (context.Request.ContentType?.Contains("xml") == true)
            {
                using var reader = new StreamReader(context.Request.Body);
                var serializer = new XmlSerializer(typeof(CreateUrlRequest));
                try { request = (CreateUrlRequest?)serializer.Deserialize(reader); } catch { }
            }

            if (request == null || string.IsNullOrWhiteSpace(request.Url))
            {
                return Results.BadRequest(new { Error = "Invalid request payload." });
            }

            var link = await linkService.CreateLink(request.Url, 1);
            return NegotiateResponse(context, link, StatusCodes.Status201Created);
        });

        group.MapGet("/urls", async (HttpContext context, ILinkService linkService) =>
        {
            var links = await linkService.GetAllLinks();
            return NegotiateResponse(context, links, StatusCodes.Status200OK);
        });

        group.MapGet("/urls/{id:long}", async (HttpContext context, long id, ILinkService linkService) =>
        {
            try
            {
                var link = await linkService.GetLinkById(id);
                return NegotiateResponse(context, link, StatusCodes.Status200OK);
            }
            catch (KeyNotFoundException)
            {
                return Results.NotFound();
            }
        });

        group.MapDelete("/urls/{id:long}", async (HttpContext context, long id, ILinkService linkService) =>
        {
            try
            {
                await linkService.DeleteLink(id);
                return Results.NoContent();
            }
            catch (KeyNotFoundException)
            {
                return Results.NotFound();
            }
        });

        group.MapGet("/stats", async (HttpContext context, ILinkService linkService) =>
        {
            var stats = await linkService.GetStats();
            return NegotiateResponse(context, stats, StatusCodes.Status200OK);
        });
    }

    private static IResult NegotiateResponse<T>(HttpContext context, T data, int statusCode)
    {
        var acceptHeader = context.Request.Headers.Accept.ToString();
        if (acceptHeader.Contains("application/xml") || acceptHeader.Contains("text/xml"))
        {
            var serializer = new XmlSerializer(typeof(T));
            using var stringWriter = new StringWriter();
            serializer.Serialize(stringWriter, data);
            
            return Results.Text(stringWriter.ToString(), "application/xml", statusCode: statusCode);
        }
        else if (acceptHeader.Contains("application/json") || acceptHeader.Contains("*/*") || string.IsNullOrEmpty(acceptHeader))
        {
            return Results.Json(data, statusCode: statusCode);
        }
        
        return Results.StatusCode(StatusCodes.Status406NotAcceptable);
    }
}
