using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using CarSwipe.API.Models;
using System.Security.Claims;
using CarSwipe.API.DTOS;
using Microsoft.AspNetCore.Authorization;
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
                    carId = car.CarId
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

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetCarById(int id)
        {
            try
            {
                var car = await adatbazis.Cars
                    .Where(c => c.CarId == id)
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
                        EladoId = c.UserId,
                        EladoNev = c.User.Name,
                        Kepek = c.CarImages
                            .OrderBy(k => k.SortOrder)
                            .Select(k => k.FilePath)
                            .ToList()
                    })
                    .FirstOrDefaultAsync();

                if (car == null)
                {
                    return NotFound(new { message = "Nincs ilyen autó" });
                }

                return Ok(new
                {
                    message = "Az autó sikeresen lekérve",
                    car
                });
            }
            catch (Exception)
            { 
                return StatusCode(500, new
                {
                    message = "Hiba történt az autó lekérése során"
                });
            }
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteCar(int id)
        {
            try
            {
                int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

                var car = await adatbazis.Cars.FirstOrDefaultAsync(c => c.CarId == id);

                if(car == null)
                {
                    return NotFound(new
                    {
                        message = "Nincs ilyen auto"
                    });
                }
                if(car.UserId != userId)
                {
                    return StatusCode(403, new
                    {
                        message = "Ez nem a te autod"
                    });
                }

                adatbazis.Cars.Remove(car);
                await adatbazis.SaveChangesAsync();
                return Ok(new
                {
                    message = "Sikeres törlés"
                });
            }
            catch (Exception)
            {
                return StatusCode(500, new
                {
                    message = "valami nem jo gec"
                });
            }
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateCar(int id, [FromBody] CarDTO carDTO)
        {
            try
            {
                int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

                var car = await adatbazis.Cars.FirstOrDefaultAsync(c => c.CarId == id);

                if (car == null)
                {
                    return NotFound(new { message = "Nincs ilyen autó" });
                }
                if (car.UserId != userId)
                {
                    return StatusCode(403, new { message = "Ez nem a te autód" });
                }

                car.Marka = carDTO.Marka!;
                car.Model = carDTO.Model!;
                car.Evjarat = carDTO.Evjarat!;
                car.Futasteljesitmeny = carDTO.Futasteljesitmeny!;
                car.Uzemanyag = carDTO.Uzemanyag!;
                car.Valto = carDTO.Valto!;
                car.Karosszeria = carDTO.Karosszeria!;
                car.Teljesitmeny = carDTO.Teljesitmeny;
                car.Ar = carDTO.Ar;
                car.Leiras = carDTO.Leiras;


                await adatbazis.SaveChangesAsync();
                return Ok(new
                {
                    message = $"{id} id auto modositva"
                });
            }
            catch (Exception)
            {
                return StatusCode(500, new
                {
                    message = "valami nem jo gec"
                });
            }
        }
    }
}
