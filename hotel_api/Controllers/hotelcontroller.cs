using Microsoft.AspNetCore.Mvc;
using hotel_api.data;
using System.Data;
namespace hotel_api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HotelController : ControllerBase
    {
private static List<Hotel> hotels = new List<Hotel>
{
    new Hotel { Id = 1, Name = "Grand Plaza", Address = "123 Main St", Rating = 4.5 },
    new Hotel { Id = 2, Name = "Ocean View", Address = "456 Beach Rd", Rating = 4.8 }
};

//get :api/<hotelscontroller>
    [HttpGet]
    public ActionResult<IEnumerable<Hotel>> Get()
        {
            return Ok(hotels);
        }
    
    // Get api/hotelscontrollers>5
    [HttpGet("{id}")]
    public ActionResult<Hotel> Get(int id)
        {
            var a = hotels.FirstOrDefault(h=>h.Id==id);
            if(a == null)
             return NotFound();
            else
             return Ok(a);
        }

        [HttpPost]
        public ActionResult<Hotel> post([FromBody] Hotel value )
        {
            if(hotels.Any(h=>h.Id == value.Id))
             return BadRequest("already exist bro cant do much ");
            
            hotels.Add(value);
            return CreatedAtAction(nameof(Get) , new {id = value.Id}, value);
        }
    
    [HttpPut("{id}")]
    public ActionResult Put(int id, [FromBody] Hotel updatehotel)
        {
            var exist_hotel = hotels.FirstOrDefault(h=>h.Id == id);
            if(exist_hotel == null)
            {
                return NotFound();
            }

            exist_hotel.Name = updatehotel.Name;
            exist_hotel.Address= updatehotel.Address;
            exist_hotel.Rating = updatehotel.Rating;
             hotels.Add(exist_hotel);
 
             return NoContent();
        }

    [HttpDelete("{id}")]
      public ActionResult put(int id)
        {
            var hotel = hotels.FirstOrDefault(h=> h.Id == id);
            if(hotel == null)
            {
                return NotFound(new {message = "hotel not found "});
            }
        hotels.Remove(hotel);
        return NoContent();
        }
}}