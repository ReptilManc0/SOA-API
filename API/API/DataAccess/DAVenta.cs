using API.Context;
using API.Entity;
using System.Data;
using Microsoft.Data.SqlClient;
using API.Utils;
using Microsoft.EntityFrameworkCore;
using LicoreriaSystem.Entity;
using API.Interfaces;


namespace API.DataAccess
{
    public class DAVenta
    {
        private LicoreriaDBContext conn = new LicoreriaDBContext();
        private BEVenta venta = new BEVenta();
        private BEDetalleVenta detalleventa = new BEDetalleVenta();
        private DataSet ds = new DataSet();
        private SqlDataAdapter adapter = new SqlDataAdapter();
        private List<object> lista = new List<object>();
        private List<BEDetalleVenta> listadet = new List<BEDetalleVenta>();
        private BEMensaje msj = new BEMensaje();


        public BEMensaje RegistrarVenta(BEVenta bEVenta)
        {
            try
            {
                var conn_string = conn.Database.GetDbConnection().ConnectionString;
                adapter = new SqlDataAdapter("VEN.REGISTRAR_VENTA", conn_string);
                adapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                adapter.SelectCommand.Parameters.Add("@IDCLIENTE", SqlDbType.Int).Value = bEVenta.idcliente;
                adapter.SelectCommand.Parameters.Add("@IDTIPODOC", SqlDbType.Int).Value = bEVenta.idtipodoc;
                adapter.SelectCommand.Parameters.Add("@IDFORMAPAGO", SqlDbType.Int).Value = bEVenta.idformapago;
                adapter.SelectCommand.Parameters.Add("@CANT_TOTAL_GRAVADO", SqlDbType.Money).Value = bEVenta.cant_total_gravado;
                adapter.SelectCommand.Parameters.Add("@CANT_IGV", SqlDbType.Money).Value = bEVenta.cant_igv;
                adapter.SelectCommand.Parameters.Add("@CANT_TOTAL_VENTA", SqlDbType.Money).Value = bEVenta.cant_total_venta;
                adapter.SelectCommand.Parameters.Add("@CANT_TPAGO_USUARIO", SqlDbType.Money).Value = bEVenta.cant_tpago_usuario;
                adapter.SelectCommand.Parameters.Add("@CANT_TVUELTO", SqlDbType.Money).Value = bEVenta.cant_tvuelto;
                adapter.SelectCommand.Parameters.Add("@DESC_COD_PAGO_YAPE", SqlDbType.VarChar).Value = bEVenta.desc_cod_pago_yape == null || bEVenta.desc_cod_pago_yape == "" ? "" : bEVenta.desc_cod_pago_yape;
                adapter.SelectCommand.Parameters.Add("@USUARIO_REGISTRA", SqlDbType.Int).Value = bEVenta.usuario_registra;
                adapter.SelectCommand.Parameters.Add("@DESC_RAZON_SOCIAL", SqlDbType.VarChar).Value = bEVenta.desc_razon_social == null || bEVenta.desc_razon_social == "" ? "" : bEVenta.desc_razon_social;
                adapter.SelectCommand.Parameters.Add("@DESC_NOMBRE_CLIENTE", SqlDbType.Char).Value = bEVenta.desc_nombre_cliente == null || bEVenta.desc_nombre_cliente == "" ? "" : bEVenta.desc_nombre_cliente;
                adapter.SelectCommand.Parameters.Add("@DESC_AP_MATERNO", SqlDbType.Char).Value = bEVenta.desc_ap_materno == null || bEVenta.desc_ap_materno == "" ? "" : bEVenta.desc_ap_materno;
                adapter.SelectCommand.Parameters.Add("@DESC_AP_PATERNO", SqlDbType.Char).Value = bEVenta.desc_ap_paterno == null || bEVenta.desc_ap_paterno == "" ? "" : bEVenta.desc_ap_paterno;
                adapter.SelectCommand.Parameters.Add("@DESC_NUM_DOC", SqlDbType.Char).Value = bEVenta.desc_num_doc;

                adapter.SelectCommand.Parameters.Add("@DESC_DIRECCION", SqlDbType.VarChar).Value = bEVenta.desc_direccion == null || bEVenta.desc_direccion == "" ? "" : bEVenta.desc_direccion;
                adapter.SelectCommand.Parameters.Add("@DESC_ESTADO_PJ_SUNAT", SqlDbType.VarChar).Value = bEVenta.desc_estado_pj_sunat == null || bEVenta.desc_estado_pj_sunat == "" ? "" : bEVenta.desc_estado_pj_sunat;
                adapter.SelectCommand.Parameters.Add("@DESC_CONDICION_PJ_SUNAT", SqlDbType.VarChar).Value = bEVenta.desc_condicion_pj_sunat == null || bEVenta.desc_condicion_pj_sunat == "" ? "" : bEVenta.desc_condicion_pj_sunat;
                adapter.SelectCommand.Parameters.Add("@DESC_DEP_PJ_SUNAT", SqlDbType.VarChar).Value = bEVenta.desc_dep_pj_sunat == null || bEVenta.desc_dep_pj_sunat == "" ? "" : bEVenta.desc_dep_pj_sunat;
                adapter.SelectCommand.Parameters.Add("@DESC_DIST_PJ_SUNAT", SqlDbType.VarChar).Value = bEVenta.desc_dist_pj_sunat == null || bEVenta.desc_dist_pj_sunat == "" ? "" : bEVenta.desc_dist_pj_sunat;
                adapter.SelectCommand.Parameters.Add("@DESC_PROV_PJ_SUNAT", SqlDbType.VarChar).Value = bEVenta.desc_prov_pj_sunat == null || bEVenta.desc_prov_pj_sunat == "" ? "" : bEVenta.desc_prov_pj_sunat;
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
                msj.estado = Convert.ToInt32(ds.Tables[0].Rows[0]["ESTADO"]);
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
        public BEMensaje RegistrarDetalleVenta(BEDetalleVenta bEDetalleVenta)
        {
            try
            {
                var conn_string = conn.Database.GetDbConnection().ConnectionString;
                adapter = new SqlDataAdapter("VEN.REGISTRAR_DETALLE_VENTA", conn_string);
                adapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                adapter.SelectCommand.Parameters.Add("@IDVENTA", SqlDbType.Int).Value = bEDetalleVenta.idventa;
                adapter.SelectCommand.Parameters.Add("@IDPRODUCTO", SqlDbType.Int).Value = bEDetalleVenta.idproducto;
                adapter.SelectCommand.Parameters.Add("@CANT_CANTIDAD_PRODUCTO", SqlDbType.Decimal).Value = bEDetalleVenta.cant_cantidad_producto;
                adapter.SelectCommand.Parameters.Add("@CANT_PRECIO", SqlDbType.Money).Value = bEDetalleVenta.cant_precio;
                adapter.SelectCommand.Parameters.Add("@CANT_SUB_TOTAL", SqlDbType.Money).Value = bEDetalleVenta.cant_subtotal;
                adapter.SelectCommand.Parameters.Add("@ORDEN_DETALLE", SqlDbType.Int).Value = bEDetalleVenta.orden_detalle;
                adapter.SelectCommand.Parameters.Add("@USUARIO_REGISTRA", SqlDbType.Int).Value = bEDetalleVenta.usuario_registra;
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
                msj.estado = Convert.ToInt32(ds.Tables[0].Rows[0]["ESTADO"]);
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
        public object ListarVenta(BEDataTable _beDataTable)
        {
            try
            {
                var conn_string = conn.Database.GetDbConnection().ConnectionString;
                adapter = new SqlDataAdapter("VEN.LISTAR_VENTA", conn_string);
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
                    lista.Add(new BEVenta()
                    {
                        idventa = Convert.ToInt32(ds.Tables[1].Rows[i]["IDVENTA"]),
                        idcliente = Convert.ToInt32(ds.Tables[1].Rows[i]["IDCLIENTE"]),
                        desc_nombre_cliente = ds.Tables[1].Rows[i]["DESC_CLIENTE"] + "",
                        desc_tipo_doc = ds.Tables[1].Rows[i]["DESC_TIPO_DOC_VENTA"] + "",
                        idformapago= Convert.ToInt32(ds.Tables[1].Rows[i]["IDFORMAPAGO"]),
                        desc_forma_pago = ds.Tables[1].Rows[i]["DESC_FORMA_PAGO"] + "",
                        cant_total_gravado = Convert.ToInt32(ds.Tables[1].Rows[i]["CANT_TOTAL_GRAVADO"]),
                        cant_igv = Convert.ToDouble(ds.Tables[1].Rows[i]["CANT_IGV"]),
                        cant_total_venta = Convert.ToDouble(ds.Tables[1].Rows[i]["CANT_TOTAL_VENTA"]),
                        cant_tpago_usuario = Convert.ToDouble(ds.Tables[1].Rows[i]["CANT_TPAGO_USUARIO"]),
                        cant_tvuelto = Convert.ToDouble(ds.Tables[1].Rows[i]["CANT_TVUELTO"]),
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
        public object ListarDetallesVenta(int IdVenta)
        {
            try
            {
                var conn_string = conn.Database.GetDbConnection().ConnectionString;
                adapter = new SqlDataAdapter("VEN.LISTAR_DETALLES_VENTA", conn_string);
                adapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                adapter.SelectCommand.Parameters.Add("@IDVENTA", SqlDbType.Int).Value = IdVenta;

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
                    listadet.Add(new BEDetalleVenta() { 
                    
                    idproducto= Convert.ToInt32(ds.Tables[1].Rows[i]["IDPRODUCTO"]),
                    desc_nombre_producto= ds.Tables[1].Rows[i]["NOMBREPRODUCTO"] + "",
                    desc_unidad_medida= ds.Tables[1].Rows[i]["UNIDADMEDIDA"] + "",
                    cant_cantidad_producto= Convert.ToDouble(ds.Tables[1].Rows[i]["CANT_CANTIDAD_PRODUCTO"]),
                    desc_cod_producto=ds.Tables[1].Rows[i]["CODIGODEPRODUCTO"] + "",
                    desc_cod_barra= ds.Tables[1].Rows[i]["CODIGODEBARRA"] + "",
                    cant_precio = Convert.ToDouble(ds.Tables[1].Rows[i]["PRECIO"]),
                    cant_subtotal= Convert.ToDouble(ds.Tables[1].Rows[i]["SUBTOTAL"]),
                    iddetalleventa= Convert.ToInt32(ds.Tables[1].Rows[i]["IDDETALLEVENTA"])
                    });









                   
                }
                lista.Add(new BEVenta()
                {

                    idcliente = Convert.ToInt32(ds.Tables[1].Rows[0]["IDCLIENTE"]),
                    desc_nombre_cliente = ds.Tables[1].Rows[0]["NOMBRECLIENTE"] + "",
                    desc_num_doc = ds.Tables[1].Rows[0]["NUMERODEDOCUMENTO"] + "",
                    desc_razon_social = ds.Tables[1].Rows[0]["RAZONSOCIAL"] + "",
                    desc_estado_pj_sunat = ds.Tables[1].Rows[0]["ESTADO"] + "",
                    desc_condicion_pj_sunat = ds.Tables[1].Rows[0]["CONDICION"] + "",
                    desc_direccion = ds.Tables[1].Rows[0]["DIRECCION"] + "",
                    desc_dep_pj_sunat = ds.Tables[1].Rows[0]["DEPARTAMENTO"] + "",
                    desc_dist_pj_sunat = ds.Tables[1].Rows[0]["DISTRITO"] + "",
                    desc_prov_pj_sunat = ds.Tables[1].Rows[0]["PROVINCIA"] + "",
                    idtipodoc= Convert.ToInt32(ds.Tables[1].Rows[0]["IDTIPODOC"]),
                    idformapago = Convert.ToInt32(ds.Tables[1].Rows[0]["IDFORMAPAGO"]),
                    desc_cod_pago_yape= ds.Tables[1].Rows[0]["DESC_COD_PAGO_YAPE"] + "",
                    cant_total_venta = Convert.ToDouble(ds.Tables[1].Rows[0]["TOTALVENTA"]),
                    cant_tpago_usuario = Convert.ToDouble(ds.Tables[1].Rows[0]["TOTALPAGO"]),
                    cant_tvuelto = Convert.ToDouble(ds.Tables[1].Rows[0]["VUELTO"]),
                    det_venta_list = listadet,
                });


                var datatable = new
                {

                    recordsTotal = lista.Count(),

                    data = lista
                };

                return datatable;



            }
            catch (Exception ex)
            {
                return new Exception(ex.Message);
            }
        }

        public BEMensaje EliminarVenta(int Id)
        {
            try
            {
                var conn_string = conn.Database.GetDbConnection().ConnectionString;
                adapter = new SqlDataAdapter("VEN.ELIMINAR_VENTA", conn_string);
                adapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                adapter.SelectCommand.Parameters.Add("@IDVENTA", SqlDbType.Int).Value = Id;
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

        public object ObtenerDatosBoleta(int Id)
        {
            try
            {
                var conn_string = conn.Database.GetDbConnection().ConnectionString;
                adapter = new SqlDataAdapter("VEN.OBTENER_DATOS_BOLETA", conn_string);
                adapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                adapter.SelectCommand.Parameters.Add("@IDVENTA", SqlDbType.Int).Value = Id;
                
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
                List<BEDetalleVenta> listadetalle = new List<BEDetalleVenta>();

                for (int i = 0; i < ds.Tables[1].Rows.Count; i++)
                {
                    

                    listadetalle.Add(new BEDetalleVenta {
                        desc_nombre_producto = ds.Tables[1].Rows[i]["PRODUCTO"] + "",
                        cant_cantidad_producto= Convert.ToDouble(ds.Tables[1].Rows[i]["CANTIDAD"]),
                        cant_precio= Convert.ToDouble(ds.Tables[1].Rows[i]["PRECIO_UNITARIO"]),
                        cant_subtotal = Convert.ToDouble(ds.Tables[1].Rows[i]["SUBTOTAL"]),
                    });



                }
                lista.Add(new BEBoleta()
                {
                    idventa = Convert.ToInt32(ds.Tables[1].Rows[0]["IDVENTA"]),
                    cant_total_venta = Convert.ToDouble(ds.Tables[1].Rows[0]["TOTAL_VENTA"]),
                    cant_tpago_usuario = Convert.ToDouble(ds.Tables[1].Rows[0]["TOTAL_PAGO_USUARIO"]),
                    cant_tvuelto = Convert.ToDouble(ds.Tables[1].Rows[0]["VUELTO"]),
                    desc_nombre_cliente = ds.Tables[1].Rows[0]["DESC_NOMBRE_CLIENTE"] + "",
                    desc_razon_social = ds.Tables[1].Rows[0]["DESC_RAZON_SOCIAL"] + "",
                    desc_num_doc = ds.Tables[1].Rows[0]["NUMERO_DOCUMENTO"] + "",
                    desc_forma_pago = ds.Tables[1].Rows[0]["FORMA_PAGO"] + "",
                    det_venta_list = listadetalle,

                });

                var datatable = new
                {

                    data = lista
                };

                return datatable;



            }
            catch (Exception ex)
            {
                return new Exception(ex.Message);
            }
        }
        public BEMensaje ActualizarVenta(BEVenta bEVenta)
        {
            try
            {
                var conn_string = conn.Database.GetDbConnection().ConnectionString;
                adapter = new SqlDataAdapter("VEN.ACTUALIZAR_VENTA", conn_string);
                adapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                adapter.SelectCommand.Parameters.Add("@IDVENTA", SqlDbType.Int).Value = bEVenta.idventa;
                adapter.SelectCommand.Parameters.Add("@IDCLIENTE", SqlDbType.Int).Value = bEVenta.idcliente;
                adapter.SelectCommand.Parameters.Add("@IDTIPODOC", SqlDbType.Int).Value = bEVenta.idtipodoc;
                adapter.SelectCommand.Parameters.Add("@IDFORMAPAGO", SqlDbType.Int).Value = bEVenta.idformapago;
                adapter.SelectCommand.Parameters.Add("@CANT_TOTAL_GRAVADO", SqlDbType.Money).Value = Convert.ToDouble(bEVenta.cant_total_gravado);
                adapter.SelectCommand.Parameters.Add("@CANT_IGV", SqlDbType.Money).Value = Convert.ToDouble(bEVenta.cant_igv);
                adapter.SelectCommand.Parameters.Add("@CANT_TOTAL_VENTA", SqlDbType.Money).Value = Convert.ToDouble(bEVenta.cant_total_venta);
                adapter.SelectCommand.Parameters.Add("@CANT_TPAGO_USUARIO", SqlDbType.Money).Value = Convert.ToDouble(bEVenta.cant_tpago_usuario);
                adapter.SelectCommand.Parameters.Add("@CANT_TVUELTO", SqlDbType.Money).Value = Convert.ToDouble(bEVenta.cant_tvuelto);
                adapter.SelectCommand.Parameters.Add("@DESC_COD_PAGO_YAPE", SqlDbType.Money).Value = Convert.ToDouble(bEVenta.desc_cod_pago_yape);


                adapter.SelectCommand.Parameters.Add("@DESC_RAZON_SOCIAL", SqlDbType.VarChar).Value = bEVenta.desc_razon_social == null || bEVenta.desc_razon_social == "" ? "" : bEVenta.desc_razon_social;
                adapter.SelectCommand.Parameters.Add("@DESC_NUM_DOC", SqlDbType.VarChar).Value = bEVenta.desc_num_doc == null || bEVenta.desc_num_doc == "" ? "" : bEVenta.desc_num_doc;
                adapter.SelectCommand.Parameters.Add("@DESC_DIRECCION", SqlDbType.Char).Value = bEVenta.desc_direccion == null || bEVenta.desc_direccion == "" ? "" : bEVenta.desc_direccion;
                adapter.SelectCommand.Parameters.Add("@DESC_ESTADO_PJ_SUNAT", SqlDbType.VarChar).Value = bEVenta.desc_estado_pj_sunat == null || bEVenta.desc_estado_pj_sunat == "" ? "" : bEVenta.desc_estado_pj_sunat;
                adapter.SelectCommand.Parameters.Add("@DESC_CONDICION_PJ_SUNAT", SqlDbType.VarChar).Value = bEVenta.desc_condicion_pj_sunat == null || bEVenta.desc_condicion_pj_sunat == "" ? "" : bEVenta.desc_condicion_pj_sunat;
                adapter.SelectCommand.Parameters.Add("@DESC_DEP_PJ_SUNAT", SqlDbType.VarChar).Value = bEVenta.desc_dep_pj_sunat == null || bEVenta.desc_dep_pj_sunat == "" ? "" : bEVenta.desc_dep_pj_sunat;
                adapter.SelectCommand.Parameters.Add("@DESC_DIST_PJ_SUNAT", SqlDbType.VarChar).Value = bEVenta.desc_dist_pj_sunat == null || bEVenta.desc_dist_pj_sunat == "" ? "" : bEVenta.desc_dist_pj_sunat;
                adapter.SelectCommand.Parameters.Add("@DESC_PROV_PJ_SUNAT", SqlDbType.VarChar).Value = bEVenta.desc_prov_pj_sunat == null || bEVenta.desc_prov_pj_sunat == "" ? "" : bEVenta.desc_prov_pj_sunat;

                List<BEDetalleVenta>? det_venta_list = bEVenta.det_venta_list;

                var nuevosDetalles = new DataTable();
               
                nuevosDetalles.Columns.Add("IDPRODUCTO", typeof(int));
                nuevosDetalles.Columns.Add("CANT_CANTIDAD_PRODUCTO", typeof(decimal));
                nuevosDetalles.Columns.Add("CANT_PRECIO", typeof(decimal));
                nuevosDetalles.Columns.Add("CANT_SUB_TOTAL", typeof(decimal));
                nuevosDetalles.Columns.Add("USUARIO_REGISTRA", typeof(int));


             





                try 
                {
                    foreach (BEDetalleVenta dv in det_venta_list)
                    {
                        
                            nuevosDetalles.Rows.Add(dv.idproducto, dv.cant_cantidad_producto, dv.cant_precio, dv.cant_subtotal, Convert.ToInt32(bEVenta.usuario_actualiza));

                    }

                } 
                catch 
                { 
                
                
                
                
                }




                adapter.SelectCommand.Parameters.AddWithValue("@DETALLES_NUEVOS", nuevosDetalles);









                //adapter.SelectCommand.Parameters.Add("@IDPRODUCTO", SqlDbType.Int).Value = bEVenta.det_venta.idproducto;
                //adapter.SelectCommand.Parameters.Add("@CANT_CANTIDAD_PRODUCTO", SqlDbType.Decimal).Value = bEVenta.det_venta.cant_cantidad_producto;
                //adapter.SelectCommand.Parameters.Add("@CANT_PRECIO", SqlDbType.Money).Value = Convert.ToDouble(bEVenta.det_venta.cant_precio);
                //adapter.SelectCommand.Parameters.Add("@CANT_SUB_TOTAL", SqlDbType.Money).Value = Convert.ToDouble(bEVenta.det_venta.cant_subtotal);
                //adapter.SelectCommand.Parameters.Add("@ORDEN_DETALLE", SqlDbType.Money).Value = Convert.ToDouble(bEVenta.det_venta.orden_detalle);

                adapter.SelectCommand.Parameters.Add("@USUARIO_ACTUALIZA", SqlDbType.Money).Value = Convert.ToInt32(bEVenta.usuario_actualiza);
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

        public BEMensaje VerificarStock(BEDetalleVenta bEDetalleVenta)
        {
            try
            {
                var conn_string = conn.Database.GetDbConnection().ConnectionString;
                adapter = new SqlDataAdapter("VEN.VERIFICAR_STOCK", conn_string);
                adapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                adapter.SelectCommand.Parameters.Add("@IDPRODUCTO", SqlDbType.Int).Value = bEDetalleVenta.idproducto;
                adapter.SelectCommand.Parameters.Add("@CANT_PEDIDO", SqlDbType.Int).Value = bEDetalleVenta.cant_cantidad_producto;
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

        public BEMensaje VerificarStockActualizar(BEDetalleVenta bEDetalleVenta)
        {
            try
            {
                var conn_string = conn.Database.GetDbConnection().ConnectionString;
                adapter = new SqlDataAdapter("VEN.VERIFICAR_STOCK_ACTUALIZAR", conn_string);
                adapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                adapter.SelectCommand.Parameters.Add("@IDDETALLEVENTA", SqlDbType.Int).Value = bEDetalleVenta.iddetalleventa;
                adapter.SelectCommand.Parameters.Add("@IDPRODUCTO", SqlDbType.Int).Value = bEDetalleVenta.idproducto;
                adapter.SelectCommand.Parameters.Add("@CANT_NUEVA", SqlDbType.Int).Value = bEDetalleVenta.cant_cantidad_producto;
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





