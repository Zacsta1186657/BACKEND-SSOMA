using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SSOMA.Application.DTOs;
using SSOMA.Application.Interfaces;

namespace SSOMA.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ArchivosController(IArchivoService service) : ControllerBase
{
    private int UserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    private string UserRole => User.FindFirstValue(ClaimTypes.Role) ?? "";
    private bool CanManagePrivate => UserRole == "ADMIN" || UserRole == "GESTION";

    [HttpGet]
    public async Task<IActionResult> GetByParent([FromQuery] int? parentId) =>
        Ok(await service.GetByParentIdAsync(parentId, UserId, CanManagePrivate));

    [HttpPost("carpeta")]
    public async Task<IActionResult> CreateCarpeta([FromBody] CreateCarpetaDto dto)
    {
        var result = await service.CreateCarpetaAsync(dto, UserId, CanManagePrivate);
        return Ok(result);
    }

    [HttpPost("upload")]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> Upload([FromForm] UploadArchivoRequest request)
    {
        if (request.File == null || request.File.Length == 0)
            return BadRequest(new { message = "No se proporcionó ningún archivo" });

        var result = await service.UploadArchivoAsync(request.File, request.ParentId, request.Visibilidad, UserId, CanManagePrivate);
        return Ok(result);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        if (!CanManagePrivate)
            return Forbid();

        try { await service.DeleteAsync(id); return NoContent(); }
        catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
    }

    [HttpGet("{id:int}/download")]
    public async Task<IActionResult> Download(int id)
    {
        try
        {
            var (path, nombre, ext) = await service.GetFileForDownloadAsync(id);
            var contentType = ext?.ToLower() switch
            {
                "pdf"  => "application/pdf",
                "jpg" or "jpeg" => "image/jpeg",
                "png"  => "image/png",
                "gif"  => "image/gif",
                "webp" => "image/webp",
                "doc"  => "application/msword",
                "docx" => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
                "xls"  => "application/vnd.ms-excel",
                "xlsx" => "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                "txt"  => "text/plain",
                "zip"  => "application/zip",
                _      => "application/octet-stream",
            };
            return PhysicalFile(path, contentType, nombre);
        }
        catch (KeyNotFoundException ex)  { return NotFound(new { message = ex.Message }); }
        catch (Exception ex)             { return BadRequest(new { message = ex.Message }); }
    }

    [HttpGet("{id:int}/preview")]
    public async Task<IActionResult> Preview(int id)
    {
        try
        {
            var (path, nombre, ext) = await service.GetFileForDownloadAsync(id);
            var contentType = ext?.ToLower() switch
            {
                "pdf"  => "application/pdf",
                "jpg" or "jpeg" => "image/jpeg",
                "png"  => "image/png",
                "gif"  => "image/gif",
                "webp" => "image/webp",
                "txt"  => "text/plain",
                _      => null,
            };
            if (contentType == null)
                return BadRequest(new { message = "Este tipo de archivo no soporta vista previa" });

            // Inline: el browser lo muestra en lugar de descargarlo
            var bytes = await System.IO.File.ReadAllBytesAsync(path);
            Response.Headers.Append("Content-Disposition", $"inline; filename=\"{nombre}\"");
            return File(bytes, contentType);
        }
        catch (KeyNotFoundException ex)  { return NotFound(new { message = ex.Message }); }
        catch (Exception ex)             { return BadRequest(new { message = ex.Message }); }
    }
}
