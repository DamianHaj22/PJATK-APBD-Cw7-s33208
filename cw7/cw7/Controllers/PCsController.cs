using Microsoft.AspNetCore.Mvc;
using cw7.DTOs;
using cw7.Services;

namespace cw7.Controllers;

[Route("api/pcs")]
[ApiController]
public class PCsController : ControllerBase
{
    private readonly IPcsService _pcsService;

    public PCsController(IPcsService pcsService)
    {
        _pcsService = pcsService;
    }

    [HttpGet]
    public async Task<IActionResult> GetPcs()
    {
        var pcs = await _pcsService.GetPcsAsync();
        return Ok(pcs);
    }

    [HttpGet("{id}/components")]
    public async Task<IActionResult> GetPcWithComponents(int id)
    {
        var pc = await _pcsService.GetPcWithComponentsAsync(id);
        
        if (pc == null)
        {
            return NotFound();
        }

        return Ok(pc);
    }

    [HttpPost]
    public async Task<IActionResult> CreatePc([FromBody] PCCreateDto dto)
    {
        var createdPc = await _pcsService.AddPcAsync(dto);
        return StatusCode(201, createdPc);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdatePc(int id, [FromBody] PCCreateDto dto)
    {
        var isUpdated = await _pcsService.UpdatePcAsync(id, dto);

        if (!isUpdated)
        {
            return NotFound();
        }

        return Ok();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeletePc(int id)
    {
        var isDeleted = await _pcsService.DeletePcAsync(id);

        if (!isDeleted)
        {
            return NotFound();
        }

        return NoContent();
    }
}