using API.Entity;
using API.DataAccess;
using API.Interfaces;

namespace API.Repository
{
    public class RepositoryProducto : IProducto
    {
        public BEMensaje ActualizarProducto(BEProducto bEProducto)
        {
            return new DAProducto().ActualizarProducto(bEProducto);
        }

        public BEMensaje EliminarProducto(int IdProducto)
        {
            return new DAProducto().EliminarProducto(IdProducto);
        }

        public object ListarProducto(BEDataTable bEDataTable)
        {
            return new DAProducto().ListarProducto(bEDataTable);
        }

        public BEMensaje RegistrarProducto(BEProducto bEProducto)
        {
            return new DAProducto().RegistrarProducto(bEProducto);
        }
    }
}
