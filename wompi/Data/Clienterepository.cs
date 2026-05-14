using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using wompi.Models;

namespace wompi.Data
{
    public class ClienteRepository
    {
        private readonly string _cs = ConfigurationManager
            .ConnectionStrings["DefaultConnection"].ConnectionString;

        public IEnumerable<Cliente> GetAll()
        {
            var lista = new List<Cliente>();
            using (var cn = new SqlConnection(_cs))
            using (var cmd = new SqlCommand(
                "SELECT ClienteId,Nombre,Email,Telefono,Direccion,FechaRegistro " +
                "FROM dbo.Cliente ORDER BY ClienteId DESC", cn))
            {
                cn.Open();
                using (var rd = cmd.ExecuteReader())
                    while (rd.Read()) lista.Add(Map(rd));
            }
            return lista;
        }

        public Cliente GetById(int id)
        {
            using (var cn = new SqlConnection(_cs))
            using (var cmd = new SqlCommand(
                "SELECT ClienteId,Nombre,Email,Telefono,Direccion,FechaRegistro " +
                "FROM dbo.Cliente WHERE ClienteId=@id", cn))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                cn.Open();
                using (var rd = cmd.ExecuteReader(CommandBehavior.SingleRow))
                    return rd.Read() ? Map(rd) : null;
            }
        }

        public int Insert(Cliente c)
        {
            using (var cn = new SqlConnection(_cs))
            using (var cmd = new SqlCommand(
                @"INSERT INTO dbo.Cliente (Nombre,Email,Telefono,Direccion)
                  VALUES (@Nombre,@Email,@Telefono,@Direccion);
                  SELECT SCOPE_IDENTITY();", cn))
            {
                cmd.Parameters.Add("@Nombre", SqlDbType.VarChar, 100).Value = c.Nombre;
                cmd.Parameters.Add("@Email", SqlDbType.VarChar, 100).Value = c.Email;
                cmd.Parameters.Add("@Telefono", SqlDbType.VarChar, 20).Value = (object)c.Telefono ?? DBNull.Value;
                cmd.Parameters.Add("@Direccion", SqlDbType.VarChar, 200).Value = (object)c.Direccion ?? DBNull.Value;
                cn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        public void Update(Cliente c)
        {
            using (var cn = new SqlConnection(_cs))
            using (var cmd = new SqlCommand(
                @"UPDATE dbo.Cliente SET Nombre=@Nombre,Email=@Email,
                  Telefono=@Telefono,Direccion=@Direccion
                  WHERE ClienteId=@id", cn))
            {
                cmd.Parameters.Add("@Nombre", SqlDbType.VarChar, 100).Value = c.Nombre;
                cmd.Parameters.Add("@Email", SqlDbType.VarChar, 100).Value = c.Email;
                cmd.Parameters.Add("@Telefono", SqlDbType.VarChar, 20).Value = (object)c.Telefono ?? DBNull.Value;
                cmd.Parameters.Add("@Direccion", SqlDbType.VarChar, 200).Value = (object)c.Direccion ?? DBNull.Value;
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = c.ClienteId;
                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(int id)
        {
            using (var cn = new SqlConnection(_cs))
            using (var cmd = new SqlCommand("DELETE FROM dbo.Cliente WHERE ClienteId=@id", cn))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        private static Cliente Map(SqlDataReader rd) => new Cliente
        {
            ClienteId = rd.GetInt32(0),
            Nombre = rd.GetString(1),
            Email = rd.GetString(2),
            Telefono = rd.IsDBNull(3) ? null : rd.GetString(3),
            Direccion = rd.IsDBNull(4) ? null : rd.GetString(4),
            FechaRegistro = rd.GetDateTime(5)
        };
    }
}