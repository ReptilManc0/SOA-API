using API.Entity;
using LicoreriaSystem.Entity;

namespace API.Interfaces
{
    public interface IVenta
    {
        BEMensaje RegistrarVenta(BEVenta bEVenta);
        object ListarVenta(BEDataTable bEDataTable);
        object ListarTipoPago(BEDataTable bEDataTable);
        object ListarTipoVenta(BEDataTable bEDataTable);
        BEMensaje RegistrarDetalleVenta(BEDetalleVenta bDetalleEVenta);
        BEMensaje ActualizarVenta(BEVenta bEVenta);
        BEMensaje EliminarVenta(int IdVenta);
        object ObtenerDatosBoleta(int IdVenta);
        public object ListarDetallesVenta(int IdVenta);
        public BEMensaje VerificarStock(BEDetalleVenta bEDetalleVenta);
        public BEMensaje VerificarStockActualizar(BEDetalleVenta bEDetalleVenta);
    }
}
