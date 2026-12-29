using System.Security.Claims;
using System.IdentityModel.Tokens.Jwt;
using backend.Contracts.Categories;
using backend.Interfaces;
using backend.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers
{
    [Route("api/categories")]
    [ApiController]
    public class CategoriesController(ICategoriesService categoriesService) : ControllerBase
    {
        [Authorize]
        [HttpGet]
        [ProducesResponseType(typeof(List<CategoryResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<List<CategoryResponse>>> GetAll(CancellationToken cancellationToken)
        {
            if (!TryGetUserId(out var userId))
                return Unauthorized();

            var categoriesByUserId = await categoriesService.GetAllCategoriesByUserAsync(userId, cancellationToken);

            var response = categoriesByUserId
                .Select(category => new CategoryResponse(
                    category.Id,
                    category.UserId,
                    category.IsActive,
                    category.Name,
                    category.Type))
                .ToList();

            return Ok(response);
        }

        [Authorize]
        [HttpPost]
        [ProducesResponseType(typeof(CategoryResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<CategoryResponse>> Create(
            [FromBody] CreateCategoryRequest request,
            CancellationToken cancellationToken)
        {
            if (!TryGetUserId(out var userId))
                return Unauthorized();

            var category = new Category
            {
                Name = request.Name,
                Type = request.Type,
                Color = request.Color,
                Icon = request.Icon,
                IsActive = request.IsActive
            };

            var newCategory = await categoriesService.CreateCategoryAsync(userId, category, cancellationToken);

            var response = new CategoryResponse(
                newCategory.Id,
                newCategory.UserId,
                newCategory.IsActive,
                newCategory.Name,
                newCategory.Type);

            return StatusCode(StatusCodes.Status201Created, response);
        }

        [Authorize]
        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(CategoryResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<CategoryResponse>> Update(
            int id,
            [FromBody] UpdateCategoryRequest request,
            CancellationToken cancellationToken)
        {
            if (!TryGetUserId(out var userId))
                return Unauthorized();

            var category = new Category
            {
                Name = request.Name,
                Type = request.Type,
                Color = request.Color,
                Icon = request.Icon
            };

            var categoryUpdated = await categoriesService.UpdateCategoryAsync(userId, id, category, cancellationToken);

            if (categoryUpdated is null)
                return NotFound();

            var response = new CategoryResponse(
                categoryUpdated.Id,
                categoryUpdated.UserId,
                categoryUpdated.IsActive,
                categoryUpdated.Name,
                categoryUpdated.Type);

            return Ok(response);
        }

        [Authorize]
        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Deactivate(int id, CancellationToken cancellationToken)
        {
            if (!TryGetUserId(out var userId))
                return Unauthorized();

            var categoryDeactivated = await categoriesService.DeactivateCategoryAsync(userId, id, cancellationToken);

            if (!categoryDeactivated)
                return NotFound();

            return NoContent();
        }

        private bool TryGetUserId(out Guid userId)
        {
            var userIdClaim = User.FindFirstValue(JwtRegisteredClaimNames.Sub);
            return Guid.TryParse(userIdClaim, out userId);
        }
    }
}
