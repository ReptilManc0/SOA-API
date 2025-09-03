using API.DataAccess;
using API.Entity;
using API.Interfaces;
using LicoreriaSystem.Entity;

namespace API.Repository
{
    public class RepositoryCliente : ICliente
    {
        public object ListarClienteBoleta(BEDataTable bEDataTable)
        {
            return new DACliente().ListarClienteBoleta(bEDataTable);
        }

        public object ListarClienteFactura(BEDataTable bEDataTable)
        {
            return new DACliente().ListarClienteFactura(bEDataTable);
        }
        public object ObtenerIDporRUC(string RUC) {

            return new DACliente().ObtenerIDporRUC(RUC);
        }
        public object ObtenerClienteDNI(BECliente cliente)
        {

            return new DACliente().ObtenerClienteDNI(cliente);
        }
    }
}
