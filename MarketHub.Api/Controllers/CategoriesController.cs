using MarketHub.Application.Categories.Commands.CreateCategory;
using MarketHub.Application.Categories.Commands.DeleteCategory;
using MarketHub.Application.Categories.Commands.UpdateCategory;
using MarketHub.Application.Categories.DTOs;
using MarketHub.Application.Categories.Queries.GetCategories;
using MarketHub.Application.Categories.Queries.GetCategoryById;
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
    public class CategoriesController : ControllerBase
    {
        private readonly IMediator _mediator;

        public CategoriesController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("create")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([FromBody] CreateCategoryCommand command)
        {
            var categoryId = await _mediator.Send(command);
            return Ok(new { Id = categoryId, Message = "Category created successfully." });
        }

        [HttpPut("update/{id:guid}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateCategoryCommand command)
        {
            if (id != command.Id)
            {
                return BadRequest(new { Message = "The ID in the URL does not match the ID in the body." });
            }

            await _mediator.Send(command);
            return Ok(new { Message = "Category updated successfully." });
        }

        [HttpDelete("delete/{id:guid}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _mediator.Send(new DeleteCategoryCommand(id));
            return Ok(new { Message = "Category deleted successfully (Soft Delete)." });
        }

        [HttpGet("getall")]
        [AllowAnonymous]
        public async Task<ActionResult<List<CategoryDto>>> GetAll()
        {
            var categories = await _mediator.Send(new GetCategoriesQuery());
            return Ok(categories);
        }

        [HttpGet("getbyid/{id:guid}")]
        [AllowAnonymous]
        public async Task<ActionResult<CategoryDto>> GetById(Guid id)
        {
            var category = await _mediator.Send(new GetCategoryByIdQuery(id));
            return Ok(category);
        }
    }
}
