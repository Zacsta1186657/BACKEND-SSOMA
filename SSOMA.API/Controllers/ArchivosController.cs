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

    [HttpGet]
    public async Task<IActionResult> GetByParent([FromQuery] int? parentId) =>
        Ok(await service.GetByParentIdAsync(parentId, UserId));

    [HttpPost("carpeta")]
    public async Task<IActionResult> CreateCarpeta([FromBody] CreateCarpetaDto dto)
    {
        var result = await service.CreateCarpetaAsync(dto, UserId);
        return Ok(result);
    }

    [HttpPost("upload")]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> Upload([FromForm] UploadArchivoRequest request)
    {
        if (request.File == null || request.File.Length == 0)
            return BadRequest(new { message = "No se proporcionó ningún archivo" });

        var result = await service.UploadArchivoAsync(request.File, request.ParentId, UserId);
        return Ok(result);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        try { await service.DeleteAsync(id); return NoContent(); }
        catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
    }
}
