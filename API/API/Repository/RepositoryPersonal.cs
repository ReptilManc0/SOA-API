using API.DataAccess;
using API.Entity;
using API.Interfaces;

namespace API.Repository
{
    public class RepositoryPersonal : IPersonal
    {

        public BEMensaje ActualizarPersonal(BEPersonal bEPersonal)
        {
            throw new NotImplementedException();
        }

        public BEMensaje EliminarPersonal(int IdPersonal)
        {
            throw new NotImplementedException();
        }

        public object ListarPersonal(BEDataTable bEDataTable)
        {
            throw new NotImplementedException();
        }

        public BEMensaje CrearAccesoPersonal(BEPersonal bEPersonal)
        {
            return new DAPersonal().CrearAccesoPersonal(bEPersonal);
        }
    }
}

