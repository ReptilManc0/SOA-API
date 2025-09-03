using API.Context;
using API.Entity;
using API.Utils;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace API.DataAccess
{
    public class DAProducto
    {
        private LicoreriaDBContext conn = new LicoreriaDBContext();
        private BEProducto producto = new BEProducto();
        private DataSet ds = new DataSet();
        private SqlDataAdapter adapter = new SqlDataAdapter();
        private List<object> lista = new List<object>();
        private BEMensaje msj = new BEMensaje();

        public BEMensaje RegistrarProducto(BEProducto bEProducto)
        {
            try {
                var conn_string = conn.Database.GetDbConnection().ConnectionString;
                adapter = new SqlDataAdapter("PROD.REGISTRAR_PRODUCTO", conn_string);
                adapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                adapter.SelectCommand.Parameters.Add("@DESC_NOM_PRODUCTO", SqlDbType.VarChar).Value = bEProducto.desc_nombre_producto;
                adapter.SelectCommand.Parameters.Add("@DESC_COD_PRODUCTO", SqlDbType.VarChar).Value = bEProducto.desc_cod_producto;
                adapter.SelectCommand.Parameters.Add("@DESC_COD_BARRA", SqlDbType.VarChar).Value = bEProducto.desc_cod_barra;
                adapter.SelectCommand.Parameters.Add("@CANT_STOCK", SqlDbType.Int).Value = bEProducto.cant_stock;
                adapter.SelectCommand.Parameters.Add("@DESC_UNIDAD_MEDIDA", SqlDbType.VarChar).Value = bEProducto.desc_unidad_medida;
                adapter.SelectCommand.Parameters.Add("@FLG_PROMOCION", SqlDbType.Int).Value = bEProducto.flg_promocion;
                adapter.SelectCommand.Parameters.Add("@CANT_PRECIO", SqlDbType.Money).Value = bEProducto.cant_precio;
                adapter.SelectCommand.Parameters.Add("@USUARIO_REGISTRA", SqlDbType.Int).Value = Convert.ToInt32(bEProducto.usuario_registra);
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
            catch (Exception ex) {
                msj.estado = 0;
                msj.resultado = ex.Message;
                return msj;
            }
        }






        public object ListarProducto(BEDataTable _beDataTable)
        {
            try
            {
                var conn_string = conn.Database.GetDbConnection().ConnectionString;
                adapter = new SqlDataAdapter("PROD.LISTAR_PRODUCTO", conn_string);
                adapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                adapter.SelectCommand.Parameters.Add("@PAGINACION", SqlDbType.Int).Value = _beDataTable.CantidadOmitir;
                adapter.SelectCommand.Parameters.Add("@CANTIDAD_ELEMENTOS", SqlDbType.Int).Value = _beDataTable.CantidadRegistros;
                adapter.SelectCommand.Parameters.Add("@BUSQUEDA", SqlDbType.VarChar).Value = _beDataTable.busqueda == null || _beDataTable.busqueda == "" ? "" : _beDataTable.busqueda;
                adapter.Fill(ds);

                //Validar si trajo algun resultado
                if (ds.Tables.Count <= 0)
                {

                    msj.estado = 0;
                    msj.resultado = "No se ejecutó el procedimiento almacenado";

                    return lista;
                }
                //Mensaje que saltará si es que en el SP entró al CATCH
                if (Convert.ToInt32(ds.Tables[0].Rows[0]["ESTADO"]) == 0)
                {

                    msj.estado = 0;
                    msj.resultado = ds.Tables[0].Rows[0]["RESULTADO"] + "";

                    return lista;
                }
                msj.estado = 1;
                msj.resultado = ds.Tables[0].Rows[0]["RESULTADO"] + "";


                for (int i = 0; i < ds.Tables[1].Rows.Count; i++)
                {
                    lista.Add(new BEProducto()
                    {
                        idproducto = Convert.ToInt32(ds.Tables[1].Rows[i]["IDPRODUCTO"]),
                        desc_nombre_producto = ds.Tables[1].Rows[i]["DESC_NOM_PRODUCTO"] + "",
                        desc_cod_producto = ds.Tables[1].Rows[i]["DESC_COD_PRODUCTO"] + "",
                        desc_cod_barra = ds.Tables[1].Rows[i]["DESC_COD_BARRA"] + "",
                        cant_stock = Convert.ToInt32(ds.Tables[1].Rows[i]["CANT_STOCK"]),
                        desc_unidad_medida = ds.Tables[1].Rows[i]["DESC_UNIDAD_MEDIDA"] + "",
                        flg_promocion_texto = ds.Tables[1].Rows[i]["FLG_PROMOCION"]+"",
                        cant_precio = Convert.ToDouble(ds.Tables[1].Rows[i]["CANT_PRECIO"]),
                        fecha_hora_registro = ds.Tables[1].Rows[i]["FECH_HORA_REGISTRO"] + "",
                        usuario_registra = ds.Tables[1].Rows[i]["USUARIO_REGISTRA"] + "",
                        fecha_hora_actualiza = ds.Tables[1].Rows[i]["FECH_HORA_ACTUALIZA"] + "",
                        usuario_actualiza = ds.Tables[1].Rows[i]["USUARIO_ACTUALIZA"] + "",
                    });
                }

                int totalBotones = Integer.ConvertInt32(ds.Tables[2].Rows[0]["TOTAL"] + "") / 10;
                int residuo = Integer.ConvertInt32(ds.Tables[2].Rows[0]["TOTAL"] + "") % 10;

                if (residuo > 0)
                {
                    totalBotones += 1;
                }

                var datatable = new
                {
                    draw = _beDataTable.NroPeticion,
                    recordsTotal = lista.Count(),
                    recordsFiltered = totalBotones * 10,
                    data = lista
                };

                return datatable;



            }
            catch (Exception ex)
            {
                return new Exception(ex.Message);
            }

        }
        public BEMensaje ActualizarProducto(BEProducto bEProducto)
        {
            try
            {
                var conn_string = conn.Database.GetDbConnection().ConnectionString;
                adapter = new SqlDataAdapter("PROD.ACTUALIZAR_PRODUCTO", conn_string);
                adapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                adapter.SelectCommand.Parameters.Add("@IDPRODUCTO",SqlDbType.Int).Value=bEProducto.idproducto;
                adapter.SelectCommand.Parameters.Add("@DESC_NOM_PRODUCTO", SqlDbType.VarChar).Value = bEProducto.desc_nombre_producto;
                adapter.SelectCommand.Parameters.Add("@DESC_COD_PRODUCTO", SqlDbType.VarChar).Value = bEProducto.desc_cod_producto;
                adapter.SelectCommand.Parameters.Add("@DESC_COD_BARRA", SqlDbType.VarChar).Value = bEProducto.desc_cod_barra;
                adapter.SelectCommand.Parameters.Add("@CANT_STOCK", SqlDbType.Int).Value = bEProducto.cant_stock;
                adapter.SelectCommand.Parameters.Add("@DESC_UNIDAD_MEDIDA", SqlDbType.VarChar).Value = bEProducto.desc_unidad_medida;
                adapter.SelectCommand.Parameters.Add("@FLG_PROMOCION", SqlDbType.Int).Value = bEProducto.flg_promocion;
                adapter.SelectCommand.Parameters.Add("@CANT_PRECIO", SqlDbType.Money).Value = bEProducto.cant_precio;
                adapter.SelectCommand.Parameters.Add("@USUARIO_ACTUALIZA", SqlDbType.Int).Value = Convert.ToInt32(bEProducto.usuario_actualiza);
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

        public BEMensaje EliminarProducto(int Id)
        {
                try
                {
                    var conn_string = conn.Database.GetDbConnection().ConnectionString;
                    adapter = new SqlDataAdapter("PROD.ELIMINAR_PRODUCTO", conn_string);
                    adapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                    adapter.SelectCommand.Parameters.Add("@IDPRODUCTO", SqlDbType.Int).Value = Id;
                    adapter.Fill(ds);
                    //Validar si trajo algun resultado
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

