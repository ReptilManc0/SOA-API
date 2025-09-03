using API.Context;
using API.Entity;
using API.Interfaces;
using API.Utils;
using LicoreriaSystem.Entity;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace API.DataAccess
{
    public class DACliente
    {
        private LicoreriaDBContext conn = new LicoreriaDBContext();
        private BECliente cliente = new BECliente();
        private DataSet ds = new DataSet();
        private SqlDataAdapter adapter = new SqlDataAdapter();
        private List<object> lista = new List<object>();
        private BEMensaje msj = new BEMensaje();

        public object ListarClienteBoleta(BEDataTable _beDataTable)
        {

            try
            {
                var conn_string = conn.Database.GetDbConnection().ConnectionString;
                adapter = new SqlDataAdapter("CLI.LISTAR_CLIENTE_BOLETA", conn_string);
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
                    lista.Add(new BECliente()
                    {
                        idcliente = Convert.ToInt32(ds.Tables[1].Rows[i]["IDCLIENTE"]),
                        idtipodoc = Convert.ToInt32(ds.Tables[1].Rows[i]["IDTIPODOC"]),
                        desc_nombre_completo = ds.Tables[1].Rows[i]["DESC_NOMBRE_COMPLETO"] + "",
                        desc_num_doc = ds.Tables[1].Rows[i]["DESC_NUM_DOC"] + "",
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
        public object ListarClienteFactura(BEDataTable _beDataTable)
        {

            try
            {
                var conn_string = conn.Database.GetDbConnection().ConnectionString;
                adapter = new SqlDataAdapter("CLI.LISTAR_CLIENTE_FACTURA", conn_string);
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
                    lista.Add(new BECliente()
                    {
                        idcliente = Convert.ToInt32(ds.Tables[1].Rows[i]["IDCLIENTE"]),
                        idtipodoc = Convert.ToInt32(ds.Tables[1].Rows[i]["IDTIPODOC"]),
                        desc_razon_social = ds.Tables[1].Rows[i]["DESC_RAZON_SOCIAL"]+"",
                        desc_estado_pj_sunat = ds.Tables[1].Rows[i]["DESC_ESTADO_PJ_SUNAT"] + "",
                        desc_condicion_pj_sunat = ds.Tables[1].Rows[i]["DESC_CONDICION_PJ_SUNAT"] + "",
                        desc_direccion = ds.Tables[1].Rows[i]["DESC_DIRECCION"] + "",
                        desc_dep_pj_sunat = ds.Tables[1].Rows[i]["DESC_DEP_PJ_SUNAT"] + "",
                        desc_dist_pj_sunat = ds.Tables[1].Rows[i]["DESC_DIST_PJ_SUNAT"] + "",
                        desc_prov_pj_sunat = ds.Tables[1].Rows[i]["DESC_PROV_PJ_SUNAT"] + "",
                        desc_num_doc = ds.Tables[1].Rows[i]["DESC_NUM_DOC"] + ""
                        
                        ,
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
        public object ListarCliente(BEDataTable _beDataTable)
        {

            try
            {
                var conn_string = conn.Database.GetDbConnection().ConnectionString;
                adapter = new SqlDataAdapter("CLI.LISTAR_CLIENTE_TODOS", conn_string);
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
                    lista.Add(new BECliente()
                    {
                        idcliente = Convert.ToInt32(ds.Tables[1].Rows[i]["IDCLIENTE"]),
                        idtipodoc = Convert.ToInt32(ds.Tables[1].Rows[i]["IDTIPODOC"]),
                        desc_nombre_cliente = ds.Tables[1].Rows[i]["DESC_NOMBRE_CLIENTE"] + "",
                        desc_nombre_completo = ds.Tables[1].Rows[i]["DESC_NOMBRE_COMPLETO"] + "",
                        desc_ap_paterno = ds.Tables[1].Rows[i]["DESC_AP_PATERNO"] + "",
                        desc_ap_materno = ds.Tables[1].Rows[i]["DESC_AP_MATERNO"] + "",
                        desc_razon_social = ds.Tables[1].Rows[i]["DESC_RAZON_SOCIAL"] + "",
                        desc_estado_pj_sunat = ds.Tables[1].Rows[i]["DESC_ESTADO_PJ_SUNAT"] + "",
                        desc_direccion = ds.Tables[1].Rows[i]["DESC_DIRECCION"] + "",
                        desc_dep_pj_sunat = ds.Tables[1].Rows[i]["DESC_DEP_PJ_SUNAT"] + "",
                        desc_dist_pj_sunat = ds.Tables[1].Rows[i]["DESC_DIST_PJ_SUNAT"] + "",
                        desc_prov_pj_sunat = ds.Tables[1].Rows[i]["DESC_PROV_PJ_SUNAT"] + "",
                        desc_num_doc = ds.Tables[1].Rows[i]["DESC_NUM_DOC"] + "",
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
        public object ObtenerIDporRUC(string RUC)
        {

            try
            {
                var conn_string = conn.Database.GetDbConnection().ConnectionString;
                adapter = new SqlDataAdapter("CLI.OBTENER_ID_CLIENTE_POR_RUC", conn_string);
                adapter.SelectCommand.CommandType = CommandType.StoredProcedure;

                adapter.SelectCommand.Parameters.Add("@DESC_NUM_DOC", SqlDbType.VarChar).Value = RUC;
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


                //for (int i = 0; i < ds.Tables[1].Rows.Count; i++)
                //{
                //    lista.Add(new BECliente()
                //    {
                //        idcliente = Convert.ToInt32(ds.Tables[1].Rows[i]["IDCLIENTE"]),
                //        idtipodoc = Convert.ToInt32(ds.Tables[1].Rows[i]["IDTIPODOC"]),
                //        desc_nombre_cliente = ds.Tables[1].Rows[i]["DESC_NOMBRE_CLIENTE"] + "",
                //        desc_nombre_completo = ds.Tables[1].Rows[i]["DESC_NOMBRE_COMPLETO"] + "",
                //        desc_ap_paterno = ds.Tables[1].Rows[i]["DESC_AP_PATERNO"] + "",
                //        desc_ap_materno = ds.Tables[1].Rows[i]["DESC_AP_MATERNO"] + "",
                //        desc_razon_social = ds.Tables[1].Rows[i]["DESC_RAZON_SOCIAL"] + "",
                //        desc_estado_pj_sunat = ds.Tables[1].Rows[i]["DESC_ESTADO_PJ_SUNAT"] + "",
                //        desc_direccion = ds.Tables[1].Rows[i]["DESC_DIRECCION"] + "",
                //        desc_dep_pj_sunat = ds.Tables[1].Rows[i]["DESC_DEP_PJ_SUNAT"] + "",
                //        desc_dist_pj_sunat = ds.Tables[1].Rows[i]["DESC_DIST_PJ_SUNAT"] + "",
                //        desc_prov_pj_sunat = ds.Tables[1].Rows[i]["DESC_PROV_PJ_SUNAT"] + "",
                //        desc_num_doc = ds.Tables[1].Rows[i]["DESC_NUM_DOC"] + "",
                //    });
                //}


                string idcliente = ds.Tables[1].Rows[0]["IDCLIENTE"]+"";




                //int totalBotones = Integer.ConvertInt32(ds.Tables[2].Rows[0]["TOTAL"] + "") / 10;
                //int residuo = Integer.ConvertInt32(ds.Tables[2].Rows[0]["TOTAL"] + "") % 10;

                //if (residuo > 0)
                //{
                //    totalBotones += 1;
                //}

              

                return idcliente;



            }
            catch (Exception ex)
            {
                return new Exception(ex.Message);
            }

        }
        public object ObtenerClienteDNI(BECliente c)
        {
            string DNI = c.desc_num_doc;
            try
            {
                var conn_string = conn.Database.GetDbConnection().ConnectionString;
                adapter = new SqlDataAdapter("CLI.OBTENER_CLIENTE_POR_DNI", conn_string);
                adapter.SelectCommand.CommandType = CommandType.StoredProcedure;

                adapter.SelectCommand.Parameters.Add("@DESC_NUM_DOC", SqlDbType.VarChar).Value = DNI;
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
                if (Convert.ToInt32(ds.Tables[1].Rows[0]["ESTADO"]) == 0)
                {
                    msj.estado = 0;
                    msj.resultado = "Cliente no encontrado";
                    return lista;
                }
                msj.estado = 1;
                msj.resultado = ds.Tables[0].Rows[0]["RESULTADO"] + "";





                BECliente cliente = new BECliente(); 
                   cliente.idcliente = Convert.ToInt32(ds.Tables[1].Rows[0]["IDCLIENTE"] + "");
                   cliente.desc_nombre_cliente = ds.Tables[1].Rows[0]["DESC_NOMBRE_CLIENTE"] + "";
                   cliente.desc_ap_paterno = ds.Tables[1].Rows[0]["DESC_AP_PATERNO"] + "";
                   cliente.desc_ap_materno = ds.Tables[1].Rows[0]["DESC_AP_MATERNO"] + "";
                   cliente.desc_nombre_completo = ds.Tables[1].Rows[0]["DESC_NOMBRE_CLIENTE"] + " "+ ds.Tables[1].Rows[0]["DESC_AP_PATERNO"] + " " + ds.Tables[1].Rows[0]["DESC_AP_MATERNO"];
                   
                  return cliente;



            }
            catch (Exception ex)
            {
                return new Exception(ex.Message);
            }

        }



    }
}
