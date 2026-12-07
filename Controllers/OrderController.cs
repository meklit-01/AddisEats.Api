using AddisEats.Api.Services.OrderService;
using AddisEats.Api.DTOs;
using AddisEats.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using AddisEats.Api.Authorization;
using Microsoft.AspNetCore.RateLimiting;

namespace AddisEats.Api.Controllers;

[ApiController]
[Route("api/[controller]")]

public class OrderController : ControllerBase
{
    private readonly IOrderService _orderService;
    private readonly IAuthorizationService _authorizationService;

    public OrderController(
    IOrderService orderService,
    IAuthorizationService authorizationService)
    {
        _orderService = orderService;
        _authorizationService = authorizationService;
    }
    [HttpGet("{id}")]

    public async Task<IActionResult> GetById(int id)
    {
        var order = _orderService.GetById(id);
        if(order == null)
        {
            return NotFound();
        }

        //var result = await _authorizationService.AuthorizeAsync(
        //        User,
        //        order,
        //        OrderOperations.Read
        //    );
        //if (!result.Succeeded) 
        //{
        //    return Forbid();
        //}
        //the below and the above w/c is the commented out code result is the same
        if(order.CustomerId != int.Parse(User.FindFirst("sub")?.Value))
        {
            return Forbid();
        }

        return Ok(order);
    }
    [EnableRateLimiting("orders")]
    [HttpPost]
    public IActionResult CreateOrder([FromBody] CreateOrderDTO createDTO)
    {
        var result = _orderService.CreateOrder(createDTO);
        if (!result.IsSuccess) {
            return Problem(
                title: result.Error?.Message,
                statusCode: result.Error?.Status,
                detail: result.Error?.Code
                );
        }

        var order = result.Value;

        return CreatedAtAction(
            nameof(GetById), 
            new { id = order.Id }, order);
    }
    [HttpPut("{id}/status")]
    public async Task<IActionResult> UpdateOrderStatus(int id, [FromBody] string newStatus)
    {
        var updateResult = await _orderService.UpdateOrderStatus(id, newStatus);

        if (!updateResult.IsSuccess)
        {
            return Problem(
                title: updateResult.Error?.Message,
                statusCode: updateResult.Error?.Status,
                detail: updateResult.Error?.Code);
        }

        return Ok(updateResult.Value);
    }
    }