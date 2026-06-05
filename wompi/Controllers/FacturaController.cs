using System;
using System.IO;
using System.Web.Mvc;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using wompi.Models;
using wompi.Data;
using System.Linq;

namespace wompi.Controllers
{
    public class FacturaController : Controller
    {
        private VentasDbContext _db = new VentasDbContext();

        public ActionResult VerFactura(int id)
        {
            var reporte = new ReportClass();
            string rptPath = Server.MapPath("~/Rpts/Factura.rpt");
            if (!System.IO.File.Exists(rptPath))
            {
                return Content("<h1>Aviso</h1><p>El archivo <b>Factura.rpt</b> aún no ha sido diseñado.</p>");
            }
            reporte.FileName = rptPath;
            
            // FILTRO DIRECTO: Inyectamos el filtro de la venta sin depender de parámetros
            reporte.RecordSelectionFormula = "{venta.venta_id} = " + id;

            // IMPORTANTE: Leemos las credenciales dinámicamente desde el Web.config
            AplicarCredencialesReporte(reporte);

            Response.Buffer = false;
            Response.ClearContent();
            Response.ClearHeaders();
            Stream stream;
            try {
                stream = reporte.ExportToStream(ExportFormatType.PortableDocFormat);
            } finally {
                reporte.Close();
                reporte.Dispose();
            }
            return new FileStreamResult(stream, "application/pdf");
        }

        public Stream GenerarPdfEnMemoria(int ventaId, string rptPath)
        {
            var reporte = new ReportClass();
            reporte.FileName = rptPath;
            
            // FILTRO DIRECTO: Ignoramos los parámetros y le inyectamos la fórmula de selección directamente
            reporte.RecordSelectionFormula = "{venta.venta_id} = " + ventaId;
            
            AplicarCredencialesReporte(reporte);

            Stream stream;
            try {
                stream = reporte.ExportToStream(ExportFormatType.PortableDocFormat);
            } finally {
                reporte.Close();
                reporte.Dispose();
            }
            return stream;
        }

        private void AplicarCredencialesReporte(ReportClass reporte)
        {
            string connString = System.Configuration.ConfigurationManager.ConnectionStrings["SupabaseConnection"]?.ConnectionString;
            string dbUser = "";
            string dbPass = "";
            string dbServer = "";
            string dbPort = "";
            string dbName = "";
            
            if (!string.IsNullOrEmpty(connString))
            {
                var builder = new System.Data.Common.DbConnectionStringBuilder();
                builder.ConnectionString = connString;
                
                if (builder.ContainsKey("User Id")) dbUser = builder["User Id"].ToString();
                else if (builder.ContainsKey("Username")) dbUser = builder["Username"].ToString();
                else if (builder.ContainsKey("User")) dbUser = builder["User"].ToString();
                
                if (builder.ContainsKey("Password")) dbPass = builder["Password"].ToString();
                
                if (builder.ContainsKey("Server")) dbServer = builder["Server"].ToString();
                else if (builder.ContainsKey("Host")) dbServer = builder["Host"].ToString();
                
                if (builder.ContainsKey("Port")) dbPort = builder["Port"].ToString();
                else dbPort = "5432";
                
                if (builder.ContainsKey("Database")) dbName = builder["Database"].ToString();
                else dbName = "postgres";
            }

            // Crear la cadena de conexión ODBC DSN-less dinámica
            string odbcConnString = $"Driver={{PostgreSQL Unicode}};Server={dbServer};Port={dbPort};Database={dbName};Uid={dbUser};Pwd={dbPass};SslMode=Require;TrustServerCertificate=true;";

            foreach (Table item in reporte.Database.Tables)
            {
                TableLogOnInfo logoninfo = item.LogOnInfo;
                
                // Establecer credenciales principales
                logoninfo.ConnectionInfo.ServerName = dbServer;
                logoninfo.ConnectionInfo.DatabaseName = dbName;
                logoninfo.ConnectionInfo.UserID = dbUser;
                logoninfo.ConnectionInfo.Password = dbPass;

                // Reconstruir atributos de conexión para inyectar el Connection String de ODBC
                DbConnectionAttributes connectionAttributes = new DbConnectionAttributes();
                connectionAttributes.Collection.Clear();
                connectionAttributes.Collection.Add(new NameValuePair2("Connection String", odbcConnString));
                connectionAttributes.Collection.Add(new NameValuePair2("UseDSNProperties", "False"));

                logoninfo.ConnectionInfo.Attributes.Collection.Clear();
                logoninfo.ConnectionInfo.Attributes.Collection.Add(new NameValuePair2("Database DLL", "crdb_odbc.dll"));
                logoninfo.ConnectionInfo.Attributes.Collection.Add(new NameValuePair2("QE_DatabaseName", ""));
                logoninfo.ConnectionInfo.Attributes.Collection.Add(new NameValuePair2("QE_DatabaseType", "ODBC (RDO)"));
                logoninfo.ConnectionInfo.Attributes.Collection.Add(new NameValuePair2("QE_LogonProperties", connectionAttributes));
                logoninfo.ConnectionInfo.Attributes.Collection.Add(new NameValuePair2("QE_ServerDescription", dbServer));
                logoninfo.ConnectionInfo.Attributes.Collection.Add(new NameValuePair2("QE_SQLDB", "True"));
                logoninfo.ConnectionInfo.Attributes.Collection.Add(new NameValuePair2("SSO Enabled", "False"));

                item.ApplyLogOnInfo(logoninfo);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
