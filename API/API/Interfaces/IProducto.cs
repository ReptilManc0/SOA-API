using API.Entity;

 namespace API.Interfaces
{
    public interface IProducto
    {
        BEMensaje RegistrarProducto(BEProducto bEProducto);
        object ListarProducto(BEDataTable bEDataTable);
        BEMensaje ActualizarProducto(BEProducto bEProducto);
        BEMensaje EliminarProducto(int IdProducto);

        
    }
}
