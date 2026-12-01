using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using CarSwipe.API.Models;
using System.Security.Claims;
using CarSwipe.API.DTOS;
using Microsoft.AspNetCore.Authorization;
using System.Net.WebSockets;
using Microsoft.EntityFrameworkCore;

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

        [HttpPost("AddCar")]
        public async Task<IActionResult> AddCar([FromBody] CarDTO carDTO)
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
                    message = "Az autó sikeresen regisztrálva lett",
                    carID = car.CarId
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
        [HttpGet("MyOwnCars")]
        public async Task<IActionResult> GetMyOwnCars()
        {
            try
            {
                int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

                var cars = await adatbazis.Cars
                    .Where(c => c.UserId == userId)
                    .OrderByDescending(c => c.Letrehozva)
                    .Select(c => new
                    {
                        c.CarId,
                        c.Marka,
                        c.Model,
                        c.Evjarat,
                        c.Futasteljesitmeny,
                        c.Uzemanyag,
                        c.Valto,
                        c.Karosszeria,
                        c.Teljesitmeny,
                        c.Ar,
                        c.Leiras,
                        c.Letrehozva,
                        Kepek = c.CarImages
                        .OrderBy(k => k.SortOrder)
                        .Select(k => k.FilePath)
                        .ToList()
                    })
                    .ToListAsync();

                return StatusCode(200, new
                {
                    message = "Az autók sikeresen lekérve lettek",
                    cars = cars
                });
            }
            catch (Exception)
            {
                return StatusCode(500, new
                {
                    message = "Hiba történt az autók lekérése során"
                });
            }
        }

        [HttpGet("CarsFeed")]
        public async Task<IActionResult> GetCarsFeed()
        {
            try
            {
                int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

                var cars = await adatbazis.Cars
                    .Where(c => c.UserId != userId)
                    .Where(c => !c.Swipes.Any(s => s.UserId == userId))
                    .OrderByDescending(c => c.Letrehozva)
                    .Take(30)
                    .Select(c => new
                    {
                        c.CarId,
                        c.Marka,
                        c.Model,
                        c.Evjarat,
                        c.Futasteljesitmeny,
                        c.Uzemanyag,
                        c.Valto,
                        c.Karosszeria,
                        c.Teljesitmeny,
                        c.Ar,
                        c.Leiras,
                        c.Letrehozva,
                        Kepek = c.CarImages
                        .OrderBy(k => k.SortOrder)
                        .Select(k => k.FilePath)
                        .ToList()
                    })
                    .ToListAsync();

                return StatusCode(200, new
                {
                    message = "Az autók sikeresen lekérve lettek",
                    cars = cars
                });
            }
            catch (Exception)
            {
                return StatusCode(500, new
                {
                    message = "Hiba történt az autók lekérése során"
                });
            }
        }
    }
}
