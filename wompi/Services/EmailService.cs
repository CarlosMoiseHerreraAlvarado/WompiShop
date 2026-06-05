using System;
using System.IO;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;
using System.Configuration;

namespace wompi.Services
{
    public class EmailService
    {
        public async Task EnviarFacturaAsync(string emailDestino, string nombreCliente, int ventaId, Stream facturaPdf)
        {
            try
            {
                System.IO.File.AppendAllText(@"C:\CorreosPrueba\trace.txt", $"\n[{DateTime.Now}] Iniciando EnviarFacturaAsync para venta {ventaId}");
                string smtpHost = ConfigurationManager.AppSettings["Smtp:Host"];
                int smtpPort = int.Parse(ConfigurationManager.AppSettings["Smtp:Port"] ?? "587");
                string smtpUser = ConfigurationManager.AppSettings["Smtp:User"];
                string smtpPass = ConfigurationManager.AppSettings["Smtp:Password"];
                string fromEmail = ConfigurationManager.AppSettings["Smtp:FromEmail"];
                string fromName = ConfigurationManager.AppSettings["Smtp:FromName"];

                System.IO.File.AppendAllText(@"C:\CorreosPrueba\trace.txt", $"\n[{DateTime.Now}] Config leida. Preparando cliente Smtp");

                using (var client = new SmtpClient())
                {
                    ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                    client.DeliveryMethod = SmtpDeliveryMethod.Network;
                    client.Host = smtpHost;
                    client.Port = smtpPort;
                    client.EnableSsl = true;
                    client.UseDefaultCredentials = false;
                    client.Credentials = new NetworkCredential(smtpUser, smtpPass);

                    var msg = new MailMessage
                    {
                        From = new MailAddress(fromEmail, fromName),
                        Subject = $"Tu Factura de Compra #{ventaId} - {fromName}",
                        Body = $"Hola {nombreCliente},\n\nGracias por tu compra en {fromName}.\nAdjuntamos a este correo tu factura electrónica oficial.\n\nSaludos,\nEl equipo de {fromName}",
                        IsBodyHtml = false
                    };

                    msg.To.Add(new MailAddress(emailDestino));

                    if (facturaPdf != null)
                    {
                        System.IO.File.AppendAllText(@"C:\CorreosPrueba\trace.txt", $"\n[{DateTime.Now}] Adjuntando PDF (Tamaño: {facturaPdf.Length})");
                        facturaPdf.Position = 0;
                        msg.Attachments.Add(new Attachment(facturaPdf, $"Factura_Orden_{ventaId}.pdf", "application/pdf"));
                    }
                    else 
                    {
                        System.IO.File.AppendAllText(@"C:\CorreosPrueba\trace.txt", $"\n[{DateTime.Now}] PDF ES NULL, enviando sin adjunto");
                    }

                    System.IO.File.AppendAllText(@"C:\CorreosPrueba\trace.txt", $"\n[{DateTime.Now}] Enviando correo a {emailDestino} desde {fromEmail}...");
                    client.Send(msg);
                    System.IO.File.AppendAllText(@"C:\CorreosPrueba\trace.txt", $"\n[{DateTime.Now}] Correo enviado con exito!");
                }
            }
            catch (Exception ex)
            {
                System.IO.File.AppendAllText(@"C:\CorreosPrueba\trace.txt", $"\n[{DateTime.Now}] EXCEPCION: {ex.ToString()}");
            }
        }
    }
}
