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
    
    public class PersonalController : Controller
    {
        private IPersonal _personal;
        private BEDataTable _beDataTable;

        public PersonalController(IPersonal personal)
        {
            _personal = personal;
            _beDataTable = new BEDataTable();
        }

        [HttpPost]
        [Route("CrearAccesoPersonal")]
        public IActionResult RegistrarPersonal([FromBody] BEPersonal bEPersonal)
        {
            return Json(_personal.CrearAccesoPersonal(bEPersonal));
        }
    }
}
