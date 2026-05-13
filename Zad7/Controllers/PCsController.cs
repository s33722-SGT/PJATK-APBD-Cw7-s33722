using Microsoft.AspNetCore.Mvc;
using Zad7.DTOs.Requests;
using Zad7.Exceptions;
using Zad7.Services;

namespace Zad7.Controllers;


[Route("api/pcs")]
[ApiController]
public class PCsController(IPCService pcService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAllPCsAsync(CancellationToken cancellationToken)
    {
        return Ok(await pcService.GetAllPCsAsync(cancellationToken));
    }
    
    
    
    [HttpGet("{id:int}/components")]
    public async Task<IActionResult> GetPcDetails([FromRoute] int id, CancellationToken cancellationToken)
    {
        try
        {
            return Ok(await pcService.GetPCDetailsAsync(id, cancellationToken));
        }
        catch (NotFoundException e)
        {
            return NotFound(e.Message);
        }
    }
    
    
    [HttpPost]
    public async Task<IActionResult> CreatePc([FromBody] CreatePCRequest request, CancellationToken cancellationToken)
    {
        var newPC = await pcService.CreatePCAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetPcDetails), new { id = newPC.Id }, newPC);
    }
    
    
    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdatePC([FromRoute] int id, [FromBody] UpdatePCRequest request, CancellationToken cancellationToken)
    {
        try
        {
            await pcService.UpdatePCAsync(id, request, cancellationToken);
            return NoContent();
        }
        catch (NotFoundException e)
        {
            return NotFound(e.Message);
        }
    }
    
    
    
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeletePc(int id, CancellationToken cancellationToken)
    {
        try
        {
            await pcService.DeletePcAsync(id, cancellationToken);
            return NoContent();
        }catch(NotFoundException e)
        {
            return NotFound(e.Message);
        }
    }
}


