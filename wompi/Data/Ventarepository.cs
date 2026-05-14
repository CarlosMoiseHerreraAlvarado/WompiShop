using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using wompi.Models;

namespace wompi.Data
{
    public class VentaRepository
    {
        private readonly string _cs = ConfigurationManager
            .ConnectionStrings["DefaultConnection"].ConnectionString;

        public IEnumerable<Venta> GetAll()
        {
            var lista = new List<Venta>();
            using (var cn = new SqlConnection(_cs))
            using (var cmd = new SqlCommand(
                @"SELECT v.VentaId, v.ClienteId, c.Nombre, v.FechaVenta,
                         v.Total, v.Estado,
                         v.WompiIdEnlace, v.WompiUrlEnlace, v.WompiUrlQr,
                         v.WompiIdTransaccion, v.WompiEsAprobada
                  FROM dbo.Venta v
                  JOIN dbo.Cliente c ON c.ClienteId = v.ClienteId
                  ORDER BY v.VentaId DESC", cn))
            {
                cn.Open();
                using (var rd = cmd.ExecuteReader())
                    while (rd.Read()) lista.Add(MapVenta(rd));
            }
            return lista;
        }

        public Venta GetById(int id)
        {
            Venta v = null;
            using (var cn = new SqlConnection(_cs))
            using (var cmd = new SqlCommand(
                @"SELECT v.VentaId, v.ClienteId, c.Nombre, v.FechaVenta,
                         v.Total, v.Estado,
                         v.WompiIdEnlace, v.WompiUrlEnlace, v.WompiUrlQr,
                         v.WompiIdTransaccion, v.WompiEsAprobada
                  FROM dbo.Venta v
                  JOIN dbo.Cliente c ON c.ClienteId = v.ClienteId
                  WHERE v.VentaId = @id", cn))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                cn.Open();
                using (var rd = cmd.ExecuteReader(CommandBehavior.SingleRow))
                    if (rd.Read()) v = MapVenta(rd);
            }
            if (v != null) v.Detalle = GetDetalle(id);
            return v;
        }

        public List<VentaDetalleItem> GetDetalle(int ventaId)
        {
            var lista = new List<VentaDetalleItem>();
            using (var cn = new SqlConnection(_cs))
            using (var cmd = new SqlCommand(
                @"SELECT d.ProductoId, p.Nombre, d.Cantidad, d.PrecioUnitario
                  FROM dbo.VentaDetalle d
                  JOIN dbo.Producto p ON p.ProductoId = d.ProductoId
                  WHERE d.VentaId = @id", cn))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = ventaId;
                cn.Open();
                using (var rd = cmd.ExecuteReader())
                    while (rd.Read())
                        lista.Add(new VentaDetalleItem
                        {
                            ProductoId = rd.GetInt32(0),
                            ProductoNombre = rd.GetString(1),
                            Cantidad = rd.GetInt32(2),
                            PrecioUnitario = rd.GetDecimal(3)
                        });
            }
            return lista;
        }

        public int Insert(Venta v)
        {
            using (var cn = new SqlConnection(_cs))
            {
                cn.Open();
                using (var tx = cn.BeginTransaction())
                {
                    try
                    {
                        int ventaId;
                        using (var cmd = new SqlCommand(
                            @"INSERT INTO dbo.Venta (ClienteId, Total, Estado)
                              VALUES (@ClienteId, @Total, 'Pendiente');
                              SELECT SCOPE_IDENTITY();", cn, tx))
                        {
                            cmd.Parameters.Add("@ClienteId", SqlDbType.Int).Value = v.ClienteId;
                            cmd.Parameters.Add("@Total", SqlDbType.Decimal).Value = v.Total;
                            ventaId = Convert.ToInt32(cmd.ExecuteScalar());
                        }

                        foreach (var d in v.Detalle)
                        {
                            using (var cmd = new SqlCommand(
                                @"INSERT INTO dbo.VentaDetalle (VentaId,ProductoId,Cantidad,PrecioUnitario)
                                  VALUES (@VentaId,@ProductoId,@Cantidad,@PrecioUnitario)", cn, tx))
                            {
                                cmd.Parameters.Add("@VentaId", SqlDbType.Int).Value = ventaId;
                                cmd.Parameters.Add("@ProductoId", SqlDbType.Int).Value = d.ProductoId;
                                cmd.Parameters.Add("@Cantidad", SqlDbType.Int).Value = d.Cantidad;
                                cmd.Parameters.Add("@PrecioUnitario", SqlDbType.Decimal).Value = d.PrecioUnitario;
                                cmd.ExecuteNonQuery();
                            }
                        }

                        tx.Commit();
                        return ventaId;
                    }
                    catch { tx.Rollback(); throw; }
                }
            }
        }

        public void GuardarEnlaceWompi(int ventaId, int idEnlace, string urlEnlace, string urlQr)
        {
            using (var cn = new SqlConnection(_cs))
            using (var cmd = new SqlCommand(
                @"UPDATE dbo.Venta
                  SET WompiIdEnlace  = @IdEnlace,
                      WompiUrlEnlace = @UrlEnlace,
                      WompiUrlQr     = @UrlQr
                  WHERE VentaId = @id", cn))
            {
                cmd.Parameters.Add("@IdEnlace", SqlDbType.Int).Value = idEnlace;
                cmd.Parameters.Add("@UrlEnlace", SqlDbType.VarChar, 500).Value = urlEnlace;
                cmd.Parameters.Add("@UrlQr", SqlDbType.VarChar, 500).Value = urlQr;
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = ventaId;
                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void ActualizarEstadoPago(int ventaId, string idTransaccion, bool esAprobada)
        {
            using (var cn = new SqlConnection(_cs))
            using (var cmd = new SqlCommand(
                @"UPDATE dbo.Venta
                  SET WompiIdTransaccion = @IdTx,
                      WompiEsAprobada    = @EsAprobada,
                      Estado             = @Estado
                  WHERE VentaId = @id", cn))
            {
                cmd.Parameters.Add("@IdTx", SqlDbType.VarChar, 100).Value = idTransaccion;
                cmd.Parameters.Add("@EsAprobada", SqlDbType.Bit).Value = esAprobada;
                cmd.Parameters.Add("@Estado", SqlDbType.VarChar, 20).Value = esAprobada ? "Pagada" : "Pendiente";
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = ventaId;
                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(int id)
        {
            using (var cn = new SqlConnection(_cs))
            {
                cn.Open();
                using (var tx = cn.BeginTransaction())
                {
                    using (var cmd = new SqlCommand("DELETE FROM dbo.VentaDetalle WHERE VentaId=@id", cn, tx))
                    {
                        cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                        cmd.ExecuteNonQuery();
                    }
                    using (var cmd = new SqlCommand("DELETE FROM dbo.Venta WHERE VentaId=@id", cn, tx))
                    {
                        cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                        cmd.ExecuteNonQuery();
                    }
                    tx.Commit();
                }
            }
        }

        private static Venta MapVenta(SqlDataReader rd) => new Venta
        {
            VentaId = rd.GetInt32(0),
            ClienteId = rd.GetInt32(1),
            ClienteNombre = rd.GetString(2),
            FechaVenta = rd.GetDateTime(3),
            Total = rd.GetDecimal(4),
            Estado = rd.GetString(5),
            WompiIdEnlace = rd.IsDBNull(6) ? (int?)null : rd.GetInt32(6),
            WompiUrlEnlace = rd.IsDBNull(7) ? null : rd.GetString(7),
            WompiUrlQr = rd.IsDBNull(8) ? null : rd.GetString(8),
            WompiIdTransaccion = rd.IsDBNull(9) ? null : rd.GetString(9),
            WompiEsAprobada = rd.IsDBNull(10) ? (bool?)null : rd.GetBoolean(10)
        };
    }
}