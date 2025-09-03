namespace API.Entity
{
    public class BEDetalleVenta
    {
        public int iddetalleventa { get; set; }
        public int idventa { get; set; }
        public int idproducto { get; set; }
        public string? desc_nombre_producto { get; set; }
        public string? desc_unidad_medida { get; set; }
        public double cant_cantidad_producto { get; set; }
        public string? desc_cod_producto { get; set; }
        public string? desc_cod_barra { get; set; }
        public double cant_precio { get; set; }
        public double cant_subtotal { get; set; }
        public int orden_detalle { get; set; }
        public string? fecha_hora_registro { get; set; }
        public string? usuario_registra { get; set; }
        public string? fecha_hora_actualiza { get; set; }
        public string? usuario_actualiza { get; set; }

    }
}
