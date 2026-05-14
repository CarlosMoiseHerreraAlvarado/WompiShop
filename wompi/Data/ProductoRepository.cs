using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using wompi.Models;

namespace wompi.Data
{
    public class ProductoRepository
    {
        private readonly string _cs = ConfigurationManager
            .ConnectionStrings["DefaultConnection"].ConnectionString;

        public IEnumerable<Producto> GetAll()
        {
            var lista = new List<Producto>();
            using (var cn = new SqlConnection(_cs))
            using (var cmd = new SqlCommand(
                "SELECT ProductoId,Nombre,Descripcion,Precio,Stock " +
                "FROM dbo.Producto ORDER BY ProductoId", cn))
            {
                cn.Open();
                using (var rd = cmd.ExecuteReader())
                    while (rd.Read()) lista.Add(Map(rd));
            }
            return lista;
        }

        public Producto GetById(int id)
        {
            using (var cn = new SqlConnection(_cs))
            using (var cmd = new SqlCommand(
                "SELECT ProductoId,Nombre,Descripcion,Precio,Stock " +
                "FROM dbo.Producto WHERE ProductoId=@id", cn))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                cn.Open();
                using (var rd = cmd.ExecuteReader(CommandBehavior.SingleRow))
                    return rd.Read() ? Map(rd) : null;
            }
        }

        public int Insert(Producto p)
        {
            using (var cn = new SqlConnection(_cs))
            using (var cmd = new SqlCommand(
                @"INSERT INTO dbo.Producto (Nombre,Descripcion,Precio,Stock)
                  VALUES (@Nombre,@Descripcion,@Precio,@Stock);
                  SELECT SCOPE_IDENTITY();", cn))
            {
                cmd.Parameters.Add("@Nombre", SqlDbType.VarChar, 100).Value = p.Nombre;
                cmd.Parameters.Add("@Descripcion", SqlDbType.VarChar, 300).Value = (object)p.Descripcion ?? DBNull.Value;
                cmd.Parameters.Add("@Precio", SqlDbType.Decimal).Value = p.Precio;
                cmd.Parameters.Add("@Stock", SqlDbType.Int).Value = p.Stock;
                cn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        public void Update(Producto p)
        {
            using (var cn = new SqlConnection(_cs))
            using (var cmd = new SqlCommand(
                @"UPDATE dbo.Producto SET Nombre=@Nombre,Descripcion=@Descripcion,
                  Precio=@Precio,Stock=@Stock WHERE ProductoId=@id", cn))
            {
                cmd.Parameters.Add("@Nombre", SqlDbType.VarChar, 100).Value = p.Nombre;
                cmd.Parameters.Add("@Descripcion", SqlDbType.VarChar, 300).Value = (object)p.Descripcion ?? DBNull.Value;
                cmd.Parameters.Add("@Precio", SqlDbType.Decimal).Value = p.Precio;
                cmd.Parameters.Add("@Stock", SqlDbType.Int).Value = p.Stock;
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = p.ProductoId;
                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(int id)
        {
            using (var cn = new SqlConnection(_cs))
            using (var cmd = new SqlCommand("DELETE FROM dbo.Producto WHERE ProductoId=@id", cn))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        private static Producto Map(SqlDataReader rd) => new Producto
        {
            ProductoId = rd.GetInt32(0),
            Nombre = rd.GetString(1),
            Descripcion = rd.IsDBNull(2) ? null : rd.GetString(2),
            Precio = rd.GetDecimal(3),
            Stock = rd.GetInt32(4)
        };
    }
}