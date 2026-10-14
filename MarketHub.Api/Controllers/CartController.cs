using MarketHub.Application.Cart.Commands.AddItemToCart;
using MarketHub.Application.Cart.Commands.ClearCart;
using MarketHub.Application.Cart.DTOs;
using MarketHub.Application.Cart.Queries.GetActiveCart;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace MarketHub.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class CartController : ControllerBase
    {
        private readonly IMediator _mediator;

        public CartController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Adds an item to the active cart or updates its quantity.
        /// </summary>
        [HttpPost("ADDitems")]
        public async Task<ActionResult<ShoppingCartDto>> AddItem([FromBody] AddItemToCartCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }

        /// <summary>
        /// Retrieves the current customer's shopping cart.
        /// </summary>
        [HttpGet("getactive")]
        public async Task<ActionResult<ShoppingCartDto?>> GetActiveCart()
        {
            var result = await _mediator.Send(new GetActiveCartQuery());
            return Ok(result);
        }

        /// <summary>
        /// Empties the entire shopping cart for the current customer.
        /// </summary>
        [HttpDelete("clear")]
        public async Task<IActionResult> ClearCart()
        {
            await _mediator.Send(new ClearCartCommand());
            return Ok(new { Message = "Shopping cart cleared successfully." });
        }
    }
}
