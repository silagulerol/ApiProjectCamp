using ApiProjectCamp.WebApi.Context;
using ApiProjectCamp.WebApi.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ApiProjectCamp.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ChefsController : ControllerBase
    {
        // Bu kısımda dependency injection ile ApiContext nesnesi alınır

        private readonly ApiContext _context;

        public ChefsController(ApiContext context)
        {
            _context = context;
        }

        // Burada entity'lere yönelik CRUD işlemleri tanımlanır

        [HttpGet]
        public IActionResult GetChefs()
        {
            var values = _context.Chefs.ToList();
            return Ok(values);
        }

        [HttpPost]
        public IActionResult CreateChef(Chef chef)
        {
            // _context DbContext (represents database) nesnesi kullanılarak Chefs table'ına yeni bir chef eklenir
            _context.Chefs.Add(chef);

            // Değişiklikler veritabanına kaydedilir
            _context.SaveChanges();

            // Gelen request'e bir Ok respons'u dönülür
            return Ok("Added Chef Successfully");
        }

        [HttpDelete]

        public IActionResult DeleteChef(int id)
        {
            var value = _context.Chefs.Find(id);
            _context.Chefs.Remove(value);
            _context.SaveChanges();
            return Ok("Deletion is successful ");
        }


        [HttpGet("GetChef")]
        public IActionResult GetChef(int id)
        {
            return Ok(_context.Chefs.Find(id));
        }


        [HttpPut]
        public IActionResult UpdateChef(Chef chef)
        {
            _context.Chefs.Update(chef);
            _context.SaveChanges();
            return Ok("Update is successful");
        }
    }
}
