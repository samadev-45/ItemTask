using ItemTask.Models;
using ItemTask.Services;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;

namespace ItemTask.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ItemsController : ControllerBase
    {
        private readonly IItemServices _itemServices;

        public ItemsController(IItemServices itemServices)
        {
            _itemServices = itemServices;
        }

        [HttpGet]
        public ActionResult<List<Items>> GetAll()
        {
            try
            {
                var items = _itemServices.GetAll();
                return Ok(items);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error occurred: {ex.Message}");
                return StatusCode(500, "An unexpected error occurred");
            }
        }

        [HttpGet("{id}")]
        public ActionResult<Items> GetById(int id)
        {
            try
            {
                var item = _itemServices.GetById(id);
                if (item == null)
                {
                    return NotFound($"Item with ID {id} not found.");
                }
                return Ok(item);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error occurred: {ex.Message}");
                return StatusCode(500, "An unexpected error occurred");
            }
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, Items item)
        {
           
            if (id != item.Id)
            {
                return BadRequest("ID in URL must match the ID in the request body.");
            }

            
            if (string.IsNullOrWhiteSpace(item.Name))
            {
                return BadRequest("Item Name is required.");
            }
           

            try
            {
                var exist = _itemServices.GetById(id);
                if (exist == null)
                {
                    return NotFound($"The id {id} not found");
                }
                _itemServices.Update(id, item);
                return NoContent(); 
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error occurred: {ex.Message}");
                return StatusCode(500, "An unexpected internal error occurred");
            }
        }

        [HttpPost]
        public ActionResult<Items> Add(Items newItem)
        {
            
            if (string.IsNullOrWhiteSpace(newItem.Name))
            {
                return BadRequest("Item Name is required.");
            }

            try
            {
                _itemServices.Add(newItem);
                
                return CreatedAtAction(nameof(GetById), new { id = newItem.Id }, newItem);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error occurred: {ex.Message}");
                return StatusCode(500, "An error occurred, please try again later");
            }
        }
    }
}
