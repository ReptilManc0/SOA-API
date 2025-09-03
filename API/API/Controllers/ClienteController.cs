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
    public class ClienteController : Controller
    {
        private ICliente _Cliente;
        private BEDataTable _beDataTable;
        public ClienteController(ICliente cliente)
        {
            _Cliente = cliente;
            _beDataTable = new BEDataTable();
        }

        [HttpPost]
        [Route("ListarClienteBoleta")]

        public IActionResult ListarClienteBoleta([FromBody] BEDataTable bEDataTable)
        {
            return Json(_Cliente.ListarClienteBoleta(bEDataTable));
        }
        [HttpPost]
        [Route("ListarClienteFactura")]

        public IActionResult ListarClienteFactura([FromBody] BEDataTable bEDataTable)
        {
            return Json(_Cliente.ListarClienteFactura(bEDataTable));
        }

        [HttpGet]
        [Route("ObtenerIDporRUC/{RUC}")]

        public IActionResult ObtenerIDporRUC(string RUC)
        {
            return Json(_Cliente.ObtenerIDporRUC(RUC));
        }

        [HttpPost]
        [Route("ObtenerClienteDNI")]

        public IActionResult ObtenerClienteDNI(BECliente cliente)
        {
            return Json(_Cliente.ObtenerClienteDNI(cliente));
        }
    }
}
