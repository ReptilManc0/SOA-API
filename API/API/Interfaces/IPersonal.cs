using API.Entity;

namespace API.Interfaces
{
    public interface IPersonal
    {
        BEMensaje CrearAccesoPersonal(BEPersonal bEPersonal);
        object ListarPersonal(BEDataTable bEDataTable);
        BEMensaje ActualizarPersonal(BEPersonal bEPersonal);
        BEMensaje EliminarPersonal(int IdPersonal);

    }
}
