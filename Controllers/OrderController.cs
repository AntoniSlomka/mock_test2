using Microsoft.AspNetCore.Mvc;
using mock_test2.DTOs;
using mock_test2.Service;
using System.Reflection.Metadata.Ecma335;

namespace mock_test2.Controllers
{
    [ApiController]
    [Route("api")]
    public class OrderController : ControllerBase
    {

        private readonly IOrderService _service;

        public OrderController(IOrderService service)
        {
            _service = service;
        }

        [HttpGet]
        [Route("orders/{id:int}")]
        public async Task<ActionResult<GetOrderDTO>> getOrderById(int id)
        {
            try
            {
                return Ok(await _service.GetOrderById(id));
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpPut]
        [Route("order/{id:int}/fulfill")]
        //[FromQuerry]
        public async Task<ActionResult> fulfillOrderById(int id, [FromBody] PutStatusDTO request)
        {
            /*if (!ModelState.IsValid)
            {
                // Bad Request for invalid DTO
                return BadRequest(ModelState);
            }*/

            try
            {
                await _service.fulfillOrder(id, request);
            }
            catch (KeyNotFoundException ex)
            {
                // Not found for invalid id or Status Name
                return NotFound(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                // Conflict for already completed
                return Conflict(ex.Message);
            }

            return NoContent();
        }

        // return CreatedAt(nameof(GetOrderById), new { id = result.id }, result);

    }
}
