using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using CarSwipe.API.Models;
using System.Security.Claims;
using CarSwipe.API.DTOS;
using Microsoft.AspNetCore.Authorization;

namespace CarSwipe.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CarsController : ControllerBase
    {
        private readonly CarSwipeContext adatbazis;
        public CarsController(CarSwipeContext context)
        {
            adatbazis = context;
        }

        [HttpPost("RegisterCar")]
        public async Task<IActionResult> RegisterCar([FromBody] CarDTO carDTO)
        {
            try
            {
                int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

                var car = new Car()
                {
                    Marka = carDTO.Marka,
                    Model = carDTO.Model,
                    Evjarat = carDTO.Evjarat,
                    Futasteljesitmeny = carDTO.Futasteljesitmeny,
                    Uzemanyag = carDTO.Uzemanyag,
                    Valto = carDTO.Valto,
                    Karosszeria = carDTO.Karosszeria,
                    Teljesitmeny = carDTO.Teljesitmeny,
                    Ar = carDTO.Ar,
                    Leiras = carDTO.Leiras,
                    UserId = userId
                };
                adatbazis.Cars.Add(car);
                await adatbazis.SaveChangesAsync();
                return StatusCode(201, new
                {
                    message = "Az autó sikeresen regisztrálva lett"
                });
            }
            catch (Exception)
            {
                return StatusCode(500, new
                {
                    message = "Hiba történt az autó regisztrálása során"
                });
            }
        }
    }
}
