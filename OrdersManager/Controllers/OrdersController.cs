using Microsoft.AspNetCore.Mvc;
using OrdersManager.Application.DTOs;
using OrdersManager.Application.Services;

namespace OrdersManager.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly IOrdersService _service;

    public OrdersController(IOrdersService service)
    {
        _service = service;
    }

    [HttpGet]
    public ActionResult<IEnumerable<OrderDto>> Get()
    {
        return Ok(_service.GetAll());
    }

    [HttpPost]
    public ActionResult<OrderDto> Post([FromBody] OrderDto order)
    {
        var created = _service.Add(order);
        return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
    }

    [HttpPut("{id}")]
    public IActionResult Put(Guid id, [FromBody] OrderStatusUpdateDto payload)
    {
        if (!_service.UpdateStatus(id, payload.Status)) return NotFound();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(Guid id)
    {
        if (!_service.Delete(id)) return NotFound();
        return NoContent();
    }
}