// See https://aka.ms/new-console-template for more information
namespace Order_Notification_System
{

    class Program
    {
        static void Main()
        {
            OrderService orderService = new OrderService();
            EmailService email = new EmailService();
            SMSService sMS = new SMSService();
            email.subscribe(orderService);
            sMS.subscribe(orderService);
            orderService.neworder += o => Console.WriteLine($"log :{o}");
            while (true)
            {
                Console.WriteLine("Enter your order");
                string order = Console.ReadLine();
                orderService.NewOrderPlaced(order);
            }
        }
        public delegate void NewOrder(string OrderName);
        class OrderService
        {
            public event NewOrder neworder;
            public void NewOrderPlaced(string ordername)
            {
                if (filter(ordername))
                {

                    Console.WriteLine(ordername.FormatOrderMessage());
                    neworder?.Invoke(ordername);
                }
                else
                {
                    Console.WriteLine("Order rejected");
                }
            }
            Func<string, bool> filter = o => o.Length > 3;
        }
        class EmailService
        {
            public void subscribe(OrderService orderService)
            {
                orderService.neworder += SendEmail;
            }
            public void SendEmail(string ordername)
            {
                Console.WriteLine($"Email send for {ordername}");
            }
        }
        class SMSService
        {
            public void subscribe(OrderService orderService)
            {
                orderService.neworder += SendSMS;
            }
            public void SendSMS(string ordername)
            {
                Console.WriteLine($"SMS send for {ordername}");
            }
        }
    }
}
