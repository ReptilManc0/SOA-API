using API.DataAccess;
using API.Entity;
using API.Interfaces;
using LicoreriaSystem.Entity;

namespace API.Repository
{
    public class RepositoryVenta : IVenta
    {
        public BEMensaje ActualizarVenta(BEVenta bEVenta)
        {
            return new DAVenta().ActualizarVenta(bEVenta);
        }

        public BEMensaje EliminarVenta(int IdVenta)
        {
            return new DAVenta().EliminarVenta(IdVenta);
        }

        public object ListarTipoPago(BEDataTable bEDataTable)
        {
            throw new NotImplementedException();
        }

        public object ListarTipoVenta(BEDataTable bEDataTable)
        {
            throw new NotImplementedException();
        }

        public object ListarVenta(BEDataTable bEDataTable)
        {
            return new DAVenta().ListarVenta(bEDataTable);
        }

        public BEMensaje RegistrarVenta(BEVenta bEVenta)
        {
            return new DAVenta().RegistrarVenta(bEVenta);
        }
        public BEMensaje RegistrarDetalleVenta(BEDetalleVenta bEDetalleVenta)
        {
            return new DAVenta().RegistrarDetalleVenta(bEDetalleVenta);
        }

        public object ObtenerDatosBoleta(int IdVenta)
        {
            return new DAVenta().ObtenerDatosBoleta(IdVenta);
        }
        //ListarDetallesVenta
        public object ListarDetallesVenta(int IdVenta)
        {
            return new DAVenta().ListarDetallesVenta(IdVenta);
        }
        public BEMensaje VerificarStock(BEDetalleVenta bEDetalleVenta)
        {
            return new DAVenta().VerificarStock(bEDetalleVenta);
        }
        public BEMensaje VerificarStockActualizar(BEDetalleVenta bEDetalleVenta)
        {
            return new DAVenta().VerificarStockActualizar(bEDetalleVenta);
        }

    }
}
