using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OrderManagementCoreAPI.Models;
using OrderManagementCoreAPI.Services;
using System.Text.Json;

namespace OrderManagementCoreAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class OrderController : ControllerBase
    {
        private readonly IOrderService _service;
        private readonly IWebHostEnvironment _env;

        public OrderController(IOrderService service, IWebHostEnvironment env)
        {
            _service = service;
            _env = env;
        }

        [HttpGet]
        [Authorize(Roles = "Admin,User")]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _service.GetAllAsync());
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Admin,User")]
        public async Task<IActionResult> Get(int id)
        {
            var data = await _service.GetByIdAsync(id);
            if (data == null)
                return NotFound("Data not found");
            return Ok(data);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([FromForm] string data, List<IFormFile>? imageFiles)
        {
            try
            {
                if (string.IsNullOrEmpty(data))
                    return BadRequest("Order data is missing.");

                var order = JsonSerializer.Deserialize<OrderMaster>(data, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                if (order == null)
                    return BadRequest("Invalid order data format.");

                if (imageFiles != null && imageFiles.Count > 0)
                {
                    var folderPath = Path.Combine(_env.ContentRootPath, "wwwroot", "Images");

                    if (!Directory.Exists(folderPath))
                        Directory.CreateDirectory(folderPath);

                    var detailsList = order.OrderDetails.ToList();

                    for (int i = 0; i < imageFiles.Count; i++)
                    {
                        if (i >= detailsList.Count) break;

                        var file = imageFiles[i];
                        if (file.Length > 0)
                        {
                            var fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
                            var filePath = Path.Combine(folderPath, fileName);

                            using (var stream = new FileStream(filePath, FileMode.Create))
                            {
                                await file.CopyToAsync(stream);
                            }

                            detailsList[i].ImageUrl = fileName;
                        }
                    }
                    order.OrderDetails = detailsList;
                }

                var created = await _service.CreateAsync(order);
                return CreatedAtAction(nameof(Get), new { id = created.OrderId }, created);
            }
            catch (Exception ex)
            {
                return BadRequest($"Error: {ex.Message}");
            }
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(int id, [FromForm] string data, List<IFormFile>? imageFiles)
        {
            try
            {
                if (string.IsNullOrEmpty(data))
                    return BadRequest("Order data is missing.");

                var order = JsonSerializer.Deserialize<OrderMaster>(data, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                if (order == null)
                    return BadRequest("Invalid order data format.");

                if (imageFiles != null && imageFiles.Count > 0)
                {
                    var folderPath = Path.Combine(_env.ContentRootPath, "wwwroot", "Images");

                    if (!Directory.Exists(folderPath))
                        Directory.CreateDirectory(folderPath);

                    var detailsList = order.OrderDetails.ToList();

                    for (int i = 0; i < imageFiles.Count; i++)
                    {
                        if (i >= detailsList.Count) break;

                        var file = imageFiles[i];
                        if (file.Length > 0)
                        {
                            var fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
                            var filePath = Path.Combine(folderPath, fileName);

                            using (var stream = new FileStream(filePath, FileMode.Create))
                            {
                                await file.CopyToAsync(stream);
                            }

                            detailsList[i].ImageUrl = fileName;
                        }
                    }
                    order.OrderDetails = detailsList;
                }

                await _service.UpdateAsync(id, order);
                return Ok(order);
            }
            catch (Exception ex)
            {
                return BadRequest($"Error: {ex.Message}");
            }
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteAsync(id);
            return Ok($"Order Id: {id} Is Deleted Successfully with its associated images.");
        }
    }
}