using System;
using System.Collections.Generic;
using System.Text;
using System.Net.Mail;
using System.Net;

namespace BLL_TECNICA
{
    public class MasterMailServer
    {   //Usuario:anavieventos@gmail.com
        //Password:anavI123
        //wbtmhfcoapagzhmb
        public void EnviarMail(string pEmailOrigen, string pEmailDestino, string pPassword, string pAsunto, string pMensaje)
        {
            MailMessage vMailMessage = new MailMessage(pEmailOrigen, pEmailDestino, pAsunto, pMensaje);
            SmtpClient vSmtpClient = new SmtpClient("smtp.gmail.com")
            {
                EnableSsl = true,                
                UseDefaultCredentials = false,
                Host = "smtp.gmail.com",
                Port = 587,
                Credentials = new System.Net.NetworkCredential(pEmailOrigen,pPassword)
            };
           
            vSmtpClient.Send(vMailMessage);
            vSmtpClient.Dispose();
        }

    }
}
