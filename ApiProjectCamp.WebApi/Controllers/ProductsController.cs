using ApiProjectCamp.WebApi.Context;
using ApiProjectCamp.WebApi.Dtos.ProductDtos;
using ApiProjectCamp.WebApi.Entities;
using AutoMapper;
using FluentValidation;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace ApiProjectCamp.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly ApiContext _context;
        private readonly IValidator<Product> _validator;
        private readonly IMapper _mapper;

        public ProductsController(ApiContext context, IValidator<Product> validator, IMapper mapper)
        {
            _context = context;
            _validator = validator;
            _mapper = mapper;
        }

        [HttpGet]   
        public IActionResult GetProducts()
        {
            var values = _context.Products.ToList();
            return Ok(values);
        }

        [HttpPost] 
        public IActionResult CreateProduct(Product product)
        {
            var validationResult = _validator.Validate(product);
            if(!validationResult.IsValid)
            {
                return BadRequest(validationResult.Errors.Select(x => x.ErrorMessage));
            }
            else
            {
                _context.Products.Add(product);
                _context.SaveChanges();
                return Ok("Ürün ekleme işlemi başarılı");
            }
        }

        [HttpDelete]
        public IActionResult DeleteProduct(int id)
        {
            var value = _context.Products.Find(id);
            _context.Products.Remove(value);
            _context.SaveChanges();
            return Ok("Ürün silme işlemi başarılı");
        }

        [HttpPut]
        public IActionResult UpdateProduct(CreateProductDtos createProductDtos)
        {
            var value = _mapper.Map<Product>(createProductDtos);
            var validationResult = _validator.Validate(value);
            if (!validationResult.IsValid)
            {
                return BadRequest(validationResult.Errors.Select(x => x.ErrorMessage));
            }
            else
            {
                _context.Products.Update(value);
                _context.SaveChanges();
                return Ok("Ürün güncelleme işlemi başarılı");
            }
                
        }

        [HttpPost("CreateProductWithCategory")]
        public IActionResult CreateProductWithCategory(CreateProductDtos createProductDtos)
        {
            var value = _mapper.Map<Product>(createProductDtos);
            _context.Products.Add(value);
            _context.SaveChanges();
            return Ok("Ürün ve kategori ekleme işlemi başarılı");
        }

        [HttpGet("GetProductsWithCatgory")]
        public IActionResult GetProductsWithCategory()
        {
            var values = _context.Products.Include(x => x.Category).ToList();
            return Ok(_mapper.Map<List<GetProductsWithCategoryDtos>>(values));
        }
    }
}
