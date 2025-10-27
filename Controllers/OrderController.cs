using AutoMapper;
using WebApplication12.Models;
using WebApplication12.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace WebApplication12.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrderController : ControllerBase
    {
        private readonly IMapper _mapper;

        public OrderController(IMapper mapper)
        {
            _mapper = mapper;
        }

        [HttpGet("level4")]
        public ActionResult<OrderDto> GetOrder()
        {
            var order = new Order
            {
                OrderId = 1001,
                User = new User { Name = "Ira" },
                Items = new List<OrderItem>
                {
                    new OrderItem { ProductName = "Laptop", Quantity = 1 },
                    new OrderItem { ProductName = "Mouse", Quantity = 2 }
                }
            };
            var orderDto = _mapper.Map<OrderDto>(order);
            return Ok(orderDto);
        }
    }
}