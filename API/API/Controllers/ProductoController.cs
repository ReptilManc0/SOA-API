using API.DataAccess;
using API.Entity;
using API.Interfaces;
using API.Utils;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    
    public class ProductoController : Controller
    {
        private IProducto _producto;
        private BEDataTable _beDataTable;
        public ProductoController(IProducto producto) 
        { 
            _producto = producto;
            _beDataTable = new BEDataTable();
        }
        [HttpPost]
        [Route("RegistrarProducto")]
        public IActionResult RegistrarProducto([FromBody] BEProducto beProducto)
        {
            return Json(_producto.RegistrarProducto(beProducto));
        }

        [HttpPost]
        [Route("ListarProducto")]
        public IActionResult ListarProducto([FromBody] BEDataTable bEDataTable)
        {
            return Json(_producto.ListarProducto(bEDataTable));
        }

        [HttpPost]
        [Route("ActualizarProducto")]
        public IActionResult ActualizarProducto([FromBody] BEProducto beProducto)
        {
            return Json(_producto.ActualizarProducto(beProducto));
        }

        [HttpGet]
        [Route("EliminarProducto/{Id}")]
        public IActionResult EliminarProducto(string Id)
        {
            return Json(_producto.EliminarProducto(Integer.ConvertInt32(Id)));
        }
    }
}
