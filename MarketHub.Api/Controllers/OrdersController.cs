using MarketHub.Application.Orders.Commands.PlaceOrder;
using MarketHub.Application.Orders.Commands.UpdateOrderStatus;
using MarketHub.Application.Orders.DTOs;
using MarketHub.Application.Orders.Queries.GetCustomerOrders;
using MarketHub.Application.Orders.Queries.GetVendorOrders;
using MarketHub.Domain.Entityes;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MarketHub.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly IMediator _mediator;

        public OrdersController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Checkout: converts active shopping cart to an order, deducts stock, executes inside a transaction.
        /// </summary>
        [HttpPost("checkout")]
      
        [Authorize]
        public async Task<ActionResult<OrderDto>> Checkout([FromBody] PlaceOrderCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }

        /// <summary>
        /// Updates the status of an order (e.g., Pending -> Shipped / Delivered / Cancelled).
        /// </summary>
        [HttpPut("{id:guid}/status")]
        [Authorize(Roles = "Vendor,Admin")]
        public async Task<IActionResult> UpdateStatus(Guid id, [FromBody] OrderStatus status)
        {
            await _mediator.Send(new UpdateOrderStatusCommand(id, status));
            return Ok(new { Message = $"Order status updated to '{status}' successfully." });
        }

        /// <summary>
        /// Retrieves the current customer's order history.
        /// </summary>
        [HttpGet("getcustomer")]
        [Authorize]
        public async Task<ActionResult<List<OrderDto>>> GetCustomerOrders()
        {
            var result = await _mediator.Send(new GetCustomerOrdersQuery());
            return Ok(result);
        }

        /// <summary>
        /// Retrieves order items for products belonging to the current vendor (Multi-Tenant).
        /// </summary>
        [HttpGet("getvendor")]
        [Authorize(Roles = "Vendor")]
        public async Task<ActionResult<List<VendorOrderItemDto>>> GetVendorOrders()
        {
            var result = await _mediator.Send(new GetVendorOrdersQuery());
            return Ok(result);
        }
    }
}
