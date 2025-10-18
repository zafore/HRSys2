using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Notifications
{
    class Program
    {
        static void Main(string[] args)
        {
            Timer t = new Timer(TimerCallback, null, 0, 19900);
            Console.ReadLine();
        }
        private static void TimerCallback(Object o)
        {

            try
            {
                
                dtappsc1_HREntities HRDB = new dtappsc1_HREntities();
             
               
               

                var mail = HRDB.PrAllGetNotification().ToList();
                var GroupNo = mail.Select(x => x.NotificationId).Distinct();

                foreach (var model in GroupNo)
                {
                    var EmailInfo = mail.Where(x => x.NotificationId == model).Select(x => x.EMAILADDRESS).ToArray().ToString();
                    var SendInfo = mail.Where(x => x.NotificationId == model).ToList();
                  
                    var Email = "";
                    var Count = 0;
                    foreach (var address in SendInfo.Where(x=>x.EMAILADDRESS !=null))
                    {
                        if (Count > 0)
                            Email += ",";
                        Email += address.EMAILADDRESS;
                        Count = Count + 1;
                    }
                    Console.WriteLine(Email);

                    bool IsDone = SendEmail(Email, SendInfo.First().NotificationSubject, SendInfo.First().NotificationBody);
                    if (IsDone)
                    {
                        foreach (var Up in SendInfo)
                        {
                            var sendm = HRDB.Notifiers.Where(x => x.NotifierId == Up.NotifierId).FirstOrDefault();
                            sendm.IsSend = true;
                            HRDB.SaveChanges();
                        }

                    }

                }
                Console.WriteLine("Send Done");
                GC.Collect();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);

            }


        }
        private static bool SendEmail(string Email, string Subject, string Body)
        {

            MailMessage msg = new MailMessage();

            //new MailAddress(
            msg.To.Add(Email);


            msg.From = new MailAddress("Notification@desert-technologies.com");
            msg.Subject = Subject;
            msg.Body = Body;
            msg.IsBodyHtml = true;

            SmtpClient client = new SmtpClient();
            client.UseDefaultCredentials = false;
            client.Credentials = new System.Net.NetworkCredential("Notification@desert-technologies.com", "techDes_951@");
            //mySmtpClient.Credentials = New System.Net.NetworkCredential("email@domain.com", "password", "domain.com")
            // client.Port = 587; // You can use Port 25 if 587 is blocked (mine is!)
            client.Port = 587;

            client.Host = "smtp.office365.com";
            //client.DeliveryMethod = SmtpDeliveryMethod.Network;
            client.EnableSsl = true;

            try
            {
                client.Send(msg);
                //lblText.Text = "Message Sent Succesfully";
                return true;
            }
            catch (Exception ex)
            {
                return false;
                // lblText.Text = ex.ToString();
            }

        }

    }

}
