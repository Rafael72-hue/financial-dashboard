using System.Security.Claims;
using System.IdentityModel.Tokens.Jwt;
using backend.Contracts;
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
        [ProducesResponseType(typeof(ApiResponse<List<CategoryResponse>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<ApiResponse<List<CategoryResponse>>>> GetAll(CancellationToken cancellationToken)
        {
            if (!TryGetUserId(out var userId))
            return Unauthorized(new ApiResponse<object>("O token não contém um usuário válido."));

            var categoriesByUserId = await categoriesService.GetAllCategoriesByUserAsync(userId, cancellationToken);

            var response = categoriesByUserId
                .Select(category => new CategoryResponse(
                    category.Id,
                    category.UserId,
                    category.IsActive,
                    category.Name,
                    category.Type))
                .ToList();

            return Ok(new ApiResponse<List<CategoryResponse>>("Categorias carregadas com sucesso.", response));
        }

        [Authorize]
        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<CategoryResponse>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<ApiResponse<CategoryResponse>>> Create(
            [FromBody] CreateCategoryRequest request,
            CancellationToken cancellationToken)
        {
            if (!TryGetUserId(out var userId))
                return Unauthorized(new ApiResponse<object>("O token não contém um usuário válido."));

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

            return StatusCode(StatusCodes.Status201Created,
                new ApiResponse<CategoryResponse>("Categoria criada com sucesso.", response));
        }

        [Authorize]
        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(ApiResponse<CategoryResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<CategoryResponse>>> Update(
            int id,
            [FromBody] UpdateCategoryRequest request,
            CancellationToken cancellationToken)
        {
            if (!TryGetUserId(out var userId))
                return Unauthorized(new ApiResponse<object>("O token não contém um usuário válido."));

            var category = new Category
            {
                Name = request.Name,
                Type = request.Type,
                Color = request.Color,
                Icon = request.Icon
            };

            var categoryUpdated = await categoriesService.UpdateCategoryAsync(userId, id, category, cancellationToken);

            if (categoryUpdated is null)
                return NotFound(new ApiResponse<object>("A categoria não foi encontrada para este usuário."));

            var response = new CategoryResponse(
                categoryUpdated.Id,
                categoryUpdated.UserId,
                categoryUpdated.IsActive,
                categoryUpdated.Name,
                categoryUpdated.Type);

            return Ok(new ApiResponse<CategoryResponse>("Categoria atualizada com sucesso.", response));
        }

        [Authorize]
        [HttpDelete("{id:int}")]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Deactivate(int id, CancellationToken cancellationToken)
        {
            if (!TryGetUserId(out var userId))
                return Unauthorized(new ApiResponse<object>("O token não contém um usuário válido."));

            var categoryDeactivated = await categoriesService.DeactivateCategoryAsync(userId, id, cancellationToken);

            if (!categoryDeactivated)
                return NotFound(new ApiResponse<object>("A categoria não foi encontrada para este usuário."));

            return Ok(new ApiResponse<object>("Categoria desativada com sucesso."));
        }

        private bool TryGetUserId(out Guid userId)
        {
            var userIdClaim = User.FindFirstValue(JwtRegisteredClaimNames.Sub);
            return Guid.TryParse(userIdClaim, out userId);
        }
    }
}
