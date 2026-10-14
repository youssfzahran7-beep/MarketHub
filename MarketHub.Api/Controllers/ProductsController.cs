using MarketHub.Application.Common.Models;
using MarketHub.Application.Products.Commands.CreateProduct;
using MarketHub.Application.Products.Commands.DeleteProduct;
using MarketHub.Application.Products.Commands.UpdateProduct;
using MarketHub.Application.Products.DTOs;
using MarketHub.Application.Products.Queries.GetProductById;
using MarketHub.Application.Products.Queries.GetProducts;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace MarketHub.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ProductsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Creates a new product. VendorId is extracted securely from the JWT token (Multi-Tenant).
        /// </summary>
        [HttpPost("create")]
        [Authorize(Roles = "Vendor")]
        public async Task<IActionResult> Create([FromBody] CreateProductCommand command)
        {
            var productId = await _mediator.Send(command);
            return Ok(new { Id = productId, Message = "Product created successfully." });
        }

        /// <summary>
        /// Updates an existing product. Only the owning vendor can update their product.
        /// </summary>
        [HttpPut("{id:guid}")]
        [Authorize(Roles = "Vendor")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateProductCommand command)
        {
            if (id != command.Id)
            {
                return BadRequest(new { Message = "The ID in the URL does not match the ID in the body." });
            }

            await _mediator.Send(command);
            return Ok(new { Message = "Product updated successfully." });
        }

        /// <summary>
        /// Soft deletes a product. Only the owning vendor can delete their product.
        /// </summary>
        [HttpDelete("{id:guid}")]
        [Authorize(Roles = "Vendor")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _mediator.Send(new DeleteProductCommand(id));
            return Ok(new { Message = "Product deleted successfully (Soft Delete)." });
        }

        /// <summary>
        /// Retrieves paginated, filtered, and searchable list of products.
        /// </summary>
        [HttpGet("getall")]
        [AllowAnonymous]
        public async Task<ActionResult<PagedResult<ProductDto>>> GetAll([FromQuery] GetProductsQuery query)
        {
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        /// <summary>
        /// Retrieves single product details by ID.
        /// </summary>
        [HttpGet("getbyid/{id:guid}")]
        [AllowAnonymous]
        public async Task<ActionResult<ProductDto>> GetById(Guid id)
        {
            var product = await _mediator.Send(new GetProductByIdQuery(id));
            return Ok(product);
        }
    }
}
