using CoreApisWithGlobalDBForjenkins.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CoreApisWithGlobalDBForjenkins.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        CoreapidbContext db;
        public ProductController(CoreapidbContext db)
        {
            this.db = db;
        }
        [HttpGet("all")]
        public List<TblProduct> getProducts()
        {
            return db.TblProducts.ToList();
        }
        [HttpGet("byid/{id}")]
        public TblProduct getProduct(int id)
        {
            return db.TblProducts.Find(id);
        }
        [HttpPost("add-product")]
        public TblProduct addProduct(TblProduct p)
        {
            db.TblProducts.Add(p);
            db.SaveChanges();
            return p;
        }
    }
}
