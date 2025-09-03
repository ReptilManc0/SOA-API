using API.DataAccess;
using API.Entity;
using API.Interfaces;
using API.Utils;
using LicoreriaSystem.Entity;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class VentaController : Controller
    {
        private IVenta _venta;
        private BEDataTable _beDataTable;
        public VentaController(IVenta venta)
        {
            _venta = venta;
            _beDataTable = new BEDataTable();
        }
        //[HttpPost]
        //[Route("ListarVenta")]
        //public IActionResult ListarVenta([FromBody] BEDataTable bEDataTable)
        //{
        //    return Json(_venta.ListarVenta(bEDataTable));
        //}
        [HttpPost]
        [Route("RegistrarVenta")]
        public IActionResult RegistrarVenta([FromBody] BEVenta bEVenta)
        {
            return Json(_venta.RegistrarVenta(bEVenta));
        }
        [HttpPost]
        [Route("RegistrarDetalleVenta")]
        public IActionResult RegistrarDetalleVenta([FromBody] BEDetalleVenta bEDetalleVenta)
        {
            return Json(_venta.RegistrarDetalleVenta(bEDetalleVenta));
        }
        [HttpPost]
        [Route("ListarVenta")]
        public IActionResult ListarVenta([FromBody] BEDataTable bEDataTable)
        {
            return Json(_venta.ListarVenta(bEDataTable));
        }

        [HttpGet]
        [Route("ObtenerDatosBoleta/{Id}")]
        public IActionResult ObtenerDatosBoleta(string Id)
        {
            return Json(_venta.ObtenerDatosBoleta(Integer.ConvertInt32(Id)));
        }


        [HttpGet]
        [Route("EliminarVenta/{Id}")]
        public IActionResult EliminarVenta(string Id)
        {
            return Json(_venta.EliminarVenta(Integer.ConvertInt32(Id)));
        }
        
        [HttpGet]
        [Route("ListarDetallesVenta/{Id}")]
        public IActionResult ListarDetallesVenta(string Id)
        {
            return Json(_venta.ListarDetallesVenta(Integer.ConvertInt32(Id)));
        }
        //ActualizarVenta
        [HttpPost]
        [Route("ActualizarVenta")]
        public IActionResult ActualizarVenta([FromBody] BEVenta bEVenta)
        {
            return Json(_venta.ActualizarVenta(bEVenta));
        }

        [HttpPost]
        [Route("VerificarStock")]
        public IActionResult VerificarStock([FromBody] BEDetalleVenta bEDetalleVenta)
        {
            return Json(_venta.VerificarStock(bEDetalleVenta));
        }

        [HttpPost]
        [Route("VerificarStockActualizar")]
        public IActionResult VerificarStockActualizar([FromBody] BEDetalleVenta bEDetalleVenta)
        {
            return Json(_venta.VerificarStockActualizar(bEDetalleVenta));
        }


    }
}
