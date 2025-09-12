using Blog.Core.DTos;
using Blog.Core.Interfaces;
using Blog.Core.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Blog.APIs.Controllers
{
    [Route("api/[controller]")]
    // Root URl => https://localhost:7197
    // Base URl => https://localhost:7197/api/Categories
    // Spatial URl => ??
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        // DI Category Services
        private readonly ICategoryService _service;
        public CategoriesController(ICategoryService service)
        {
            _service = service;
        }

        // Api To Get All Categories
        // 1. Request Method
        [HttpGet] // https://localhost:7197/Categories
        // 2. Create Api
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var Categories = await _service.GetAllAsync();
                if (Categories is null || !Categories.Any())
                    return NotFound(new
                    {
                        StatusCode = StatusCodes.Status404NotFound,
                        Message = "Categories Not Found",
                        Data = new List<Category>()
                    });
                return Ok(new
                {
                    StatusCode = StatusCodes.Status200OK,
                    Message = "Categories Retrived Successfully",
                    Data = Categories
                });
            }catch(Exception ex)
            {
                return BadRequest(new
                {
                    StatusCode = StatusCodes.Status400BadRequest,
                    Message = "An Error Ocuers While Retriving Categories!",
                    Error = ex.Message
                });
            }
        }

        [HttpGet("{id}")] // https://localhost:7197/Categories/{id}
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var Category = await _service.GetByIdAsync(id);
                if (Category is null)
                    return NotFound(new
                    {
                        StatusCode = StatusCodes.Status404NotFound,
                        Message = $"Category With Id {id} Not Found",
                    });
                return Ok(new
                {
                    StatusCode = StatusCodes.Status200OK,
                    Message = "Category Retrived Successfully",
                    Data = Category

                });
            }catch(Exception ex)
            {
                return BadRequest(new
                {
                    StatusCode = StatusCodes.Status400BadRequest,
                    Message = "An Error Ocuers While Retriving Categories!",
                    Error = ex.Message
                });
            }
        }


        [HttpPost]
        public async Task<IActionResult> Create(CategoryDTo category)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(new
                    {
                        StatusCode = StatusCodes.Status400BadRequest,
                        Message = "Invalid Category Data",
                        Errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage),

                    });
                await _service.CreateAsync(category);
                return StatusCode(StatusCodes.Status201Created,new
                {
                    StatusCode = StatusCodes.Status201Created,
                    Message = "Category Created successfully"
                });
            }catch(Exception ex)
            {
                return BadRequest(new
                {
                    StatusCode = StatusCodes.Status400BadRequest,
                    Message = "An Error Ocuers While Creating Categories!",
                    Error = ex.Message
                });
            }
        }
        [HttpPut]
        public async Task<IActionResult> Update(CategoryDTo category)
        {
            try
            {
                var OldCategory = await _service.GetByIdAsync(category.Id);
                if (OldCategory is null)
                    return NotFound(new
                    {
                        StatusCode = StatusCodes.Status404NotFound,
                        Message = $"Category With Id {category.Id} Not Found",
                    });

                var result = await _service.UpdateAsync(category);
                if (result)
                    return Ok(new
                    {
                        StatusCode = StatusCodes.Status200OK,
                        Message = "Category Updated Successfully",
                        Data = await _service.GetByIdAsync(category.Id)
                    });
                else
                    return NotFound(new
                    {
                        StatusCode = StatusCodes.Status404NotFound,
                        Message = "Category Not Updated ",
                        Data = OldCategory
                    });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    StatusCode = StatusCodes.Status400BadRequest,
                    Message = "An Error Ocuers While Updating Categories!",
                    Error = ex.Message
                });
            }
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id,CategoryDTo category)
        {
            try
            {
                var OldCategory = await _service.GetByIdAsync(id);
                if (OldCategory is null)
                    return NotFound(new
                    {
                        StatusCode = StatusCodes.Status404NotFound,
                        Message = $"Category With Id {id} Not Found",
                    });

                var result = await _service.UpdateAsync(id,category);
                if (result)
                    return Ok(new
                    {
                        StatusCode = StatusCodes.Status200OK,
                        Message = "Category Updated Successfully",
                        Data = await _service.GetByIdAsync(id)
                    });
                else
                    return NotFound(new
                    {
                        StatusCode = StatusCodes.Status404NotFound,
                        Message = "Category Not Updated ",
                        Data = OldCategory
                    });
            }
            catch(Exception ex)
            {
                return BadRequest(new
                {
                    StatusCode = StatusCodes.Status400BadRequest,
                    Message = "An Error Ocuers While Updating Categories!",
                    Error = ex.Message
                });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var Category  = await _service.GetByIdAsync(id);
                if (Category is null)
                    return NotFound(new
                    {
                        StatusCode = StatusCodes.Status404NotFound,
                        Message = $"Category with Id {id} Not Found",
                    });
                var result = await _service.DeleteAsync(id);
                if (result)
                    return Ok(new
                    {

                        StatusCode = StatusCodes.Status200OK,
                        Message = "Category Deleted Successfully",
                        DeletedData = Category
                    });
                else
                    return Ok(new
                    {

                        StatusCode = StatusCodes.Status200OK,
                        Message = "Category Not Deleted",
                        DeletedData = Category
                    });
            }
            catch(Exception ex)
            {
                return BadRequest(new
                {
                    StatusCode = StatusCodes.Status400BadRequest,
                    Message = "An Error Ocuers While Deleteing Categories!",
                    Error = ex.Message
                });
            }
        }
    }
}
