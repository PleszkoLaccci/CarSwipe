using CarSwipe.API.DTOS;
using CarSwipe.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace CarSwipe.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class SwipesController : ControllerBase
    {
        private readonly CarSwipeContext adatbazis;
        public SwipesController(CarSwipeContext context)
        {
            adatbazis = context;
        }

        [HttpPost("AddSwipe")]
        public async Task<IActionResult> AddSwipe([FromBody] SwipeDTO swipeDTO)
        {
            try
            {
                int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

                var car = await adatbazis.Cars.FirstOrDefaultAsync(c => c.CarId == swipeDTO.CarId);
                if (car == null)
                {
                    return NotFound(new
                    {
                        message = "Nincs ilyen auto"
                    });
                }
                if (car.UserId == userId)
                    return BadRequest(new { message = "A saját autódat nem swipe-olhatod" });

                var swipe = await adatbazis.Swipes.FirstOrDefaultAsync(s => s.UserId == userId && s.CarId == car.CarId);

                if (swipe == null)
                {
                    adatbazis.Swipes.Add(new Swipe
                    {
                        UserId = userId,
                        CarId = car.CarId,
                        Liked = swipeDTO.Liked!.Value
                    });
                }
                else
                {
                    swipe.Liked = swipeDTO.Liked!.Value;
                }

                await adatbazis.SaveChangesAsync();
                return Ok(new
                {
                    message = "Swiped"
                });
            }
            catch (Exception)
            {
                return StatusCode(500, new
                {
                    message = "valami nem fasza"
                });
            }
        }

        [HttpGet("Liked")]
        public async Task<IActionResult> Liked()
        {
            try
            {
                int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

                var cars = await adatbazis.Swipes
                     .Where(s => s.UserId == userId && s.Liked)
                    .OrderByDescending(s => s.Letrehozva)
                    .Select(s => new
                    {
                        s.CarId,
                        s.Car.Marka,
                        s.Car.Model,
                        s.Car.Evjarat,
                        s.Car.Futasteljesitmeny,
                        s.Car.Ar,
                        Kepek = s.Car.CarImages
                            .OrderBy(k => k.SortOrder)
                            .Select(k => k.FilePath)
                            .ToList()
                    })
                    .ToListAsync();

                return Ok(new
                {
                    message = "Kedvencek lekérve",
                    cars
                });
            }
            catch (Exception)
            {
                return StatusCode(500, new
                {
                    message = "valami nem fasza"
                });
            }
        }
    }
}
