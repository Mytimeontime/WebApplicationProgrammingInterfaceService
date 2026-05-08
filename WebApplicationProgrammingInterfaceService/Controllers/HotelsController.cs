using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

using WebApplicationProgrammingInterfaceService.Data;

namespace WebApplicationProgrammingInterfaceService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HotelsController : ControllerBase
    {
        private static List<Hotel> hotels = new List<Hotel>
        {
        new Hotel { Id = 1, Name = "Hotel A", Address = "City A", Rating = 4.5 },
            new Hotel { Id = 2, Name = "Hotel B", Address = "City B", Rating = 4.0 }
        };

        // GET: HotelsController 
        [HttpGet]
        public ActionResult<IEnumerable<Hotel>> Get()
        {
            return Ok(hotels); 
        }

        // GET: HotelsController/Details/5
        [HttpGet("{id}")]
        public ActionResult Get(int id )
        {
             var hotel = hotels.FirstOrDefault(h => h.Id == id);
            if(hotel == null)
            {
                return NotFound();
            }
            return Ok(hotel);
        }

        // GET: HotelsController/Create
        [HttpPost]
        public ActionResult Post([FromBody]Hotel newhotel)
        {
            if(hotels.Any(h => h.Id == newhotel.Id))
            {
                return BadRequest("Hotel with the same Id already exists.");
            }
            hotels.Add(newhotel);
            return   CreatedAtAction(nameof(Get), new { id = newhotel.Id }, newhotel);
        }

        // POST: HotelsController/Create
        [HttpPut("{id}")]
        [ValidateAntiForgeryToken]
        public ActionResult Put(int id, [FromBody] Hotel updatedHotel)
        {
            try
            {
                var hotelExist = hotels.FirstOrDefault(x => x.Id == id);
                if (hotelExist == null)
                {
                    return NotFound();
                }
                hotelExist.Name = updatedHotel.Name;
                hotelExist.Address = updatedHotel.Address;
                hotelExist.Rating = updatedHotel.Rating;

                return NoContent();
            }
            catch
            {
                return hotels.Count == 0 ? NotFound() : StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while updating the hotel.");
            }
        }
        [HttpDelete("{id}")]
        // GET: HotelsController/Delete/5
        public ActionResult Delete(int id)
        {
            var hotel = hotels.FirstOrDefault(x => x.Id == id);
            if(hotel ==null)
            {
                return NotFound(new { message = "Hotel Not Found" });
            }
            hotels.Remove(hotel);
            return NoContent();  
        }
    }
}
