using BookingBusinessLayer;
using BookingDataAccessLayer;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace BookingAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CitiesController : ControllerBase
    {
        private readonly CitiesBusiness _business;

        public CitiesController(CitiesBusiness business)
        {
            _business = business;
        }

        // ================= GET ALL =================
        [HttpGet]
        public ActionResult<List<CityDTO>> GetAllCities()
        {
            var cities = _business.GetAllCities();
            return Ok(cities);
        }

        // ================= GET BY ID =================
        [HttpGet("{id}")]
        public ActionResult<CityDTO> GetCityById(int id)
        {
            var city = _business.GetCityById(id);

            if (city == null)
                return NotFound("City not found");

            return Ok(city);
        }

        // ================= ADD CITY =================
        [HttpPost]
        public ActionResult AddCity([FromBody] CityDTO city)
        {
            if (city == null)
                return BadRequest("Invalid city data");

            int result = _business.AddCity(city);

            if (result <= 0)
                return BadRequest("Failed to add city");

            return Ok(new
            {
                Message = "City added successfully",
                Id = result
            });
        }

        // ================= UPDATE CITY =================
        [HttpPut]
        public ActionResult UpdateCity([FromBody] CityDTO city)
        {
            if (city == null)
                return BadRequest("Invalid city data");

            int result = _business.UpdateCity(city);

            if (result <= 0)
                return BadRequest("Failed to update city");

            return Ok("City updated successfully");
        }

        // ================= DELETE CITY =================
        [HttpDelete("{id}")]
        public ActionResult DeleteCity(int id)
        {
            int result = _business.DeleteCity(id);

            if (result <= 0)
                return NotFound("City not found");

            return Ok("City deleted successfully");
        }
    }
}