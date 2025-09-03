using API.Entity;
using LicoreriaSystem.Entity;

namespace API.Interfaces
{
    public interface ICliente
    {
        object ListarClienteBoleta(BEDataTable bEDataTable);
        object ListarClienteFactura(BEDataTable bEDataTable);
        object ObtenerIDporRUC(string RUC);
        object ObtenerClienteDNI(BECliente cliente);
    }
}
