using API.Context;
using API.Entity;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;
namespace API.DataAccess
{
    public class DAPersonal
    {
        private LicoreriaDBContext conn = new LicoreriaDBContext();
        private BEPersonal personal = new BEPersonal();
        private DataSet ds = new DataSet();
        private SqlDataAdapter adapter = new SqlDataAdapter();
        private List<object> lista = new List<object>();
        private BEMensaje msj = new BEMensaje();

        public BEMensaje CrearAccesoPersonal(BEPersonal bEPersonal)
        {
            try
            {
                var conn_string = conn.Database.GetDbConnection().ConnectionString;
                adapter = new SqlDataAdapter("PER.CREAR_ACCESO_PERSONAL", conn_string);
                adapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                adapter.SelectCommand.Parameters.Add("@DESC_NOMBRE", SqlDbType.VarChar).Value = bEPersonal.desc_nombre;
                adapter.SelectCommand.Parameters.Add("@DESC_AP_PATERNO", SqlDbType.VarChar).Value = bEPersonal.desc_ap_paterno;
                adapter.SelectCommand.Parameters.Add("@DESC_AP_MATERNO", SqlDbType.VarChar).Value = bEPersonal.desc_ap_materno;
                adapter.SelectCommand.Parameters.Add("@DESC_DNI", SqlDbType.Char).Value = bEPersonal.desc_dni;
                adapter.SelectCommand.Parameters.Add("@DESC_DIRECCION", SqlDbType.VarChar).Value = bEPersonal.desc_direccion;
                adapter.SelectCommand.Parameters.Add("@DESC_TELEFONO", SqlDbType.Char).Value = bEPersonal.desc_telefono;
                adapter.SelectCommand.Parameters.Add("@DESC_CORREO", SqlDbType.Char).Value = bEPersonal.desc_correo;
                adapter.SelectCommand.Parameters.Add("@DESC_USUARIO", SqlDbType.Char).Value = bEPersonal.desc_usuario;
                adapter.SelectCommand.Parameters.Add("@DESC_CLAVE", SqlDbType.Char).Value = bEPersonal.desc_clave;
                adapter.SelectCommand.Parameters.Add("@USUARIO_REGISTRA", SqlDbType.Char).Value = bEPersonal.usuario_registra;
                adapter.SelectCommand.Parameters.Add("@IDPERFIL", SqlDbType.Int).Value = Convert.ToInt32(bEPersonal.idperfil);
                adapter.Fill(ds);
                if (ds.Tables.Count <= 0)
                {
                    msj.estado = 0;
                    msj.resultado = "No se ejecutó el procedimiento almacenado";
                    return msj;
                }
                //Mensaje que saltará si es que en el SP entró al CATCH
                if (Convert.ToInt32(ds.Tables[0].Rows[0]["ESTADO"]) == 0)
                {
                    msj.estado = 0;
                    msj.resultado = ds.Tables[0].Rows[0]["RESULTADO"] + "";
                    return msj;
                }
                //Si toda la peticion fue correcta
                msj.estado = 1;
                msj.resultado = ds.Tables[0].Rows[0]["RESULTADO"] + "";
                return msj;

            }
            catch (Exception ex)
            {
                msj.estado = 0;
                msj.resultado = ex.Message;
                return msj;
            }
        }

    }
}
