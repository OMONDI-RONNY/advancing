class Program
{
    static void Main()
    {
        BusinessLogic initialize = new BusinessLogic();
        AddCustomers(initialize);
        AddOrdes(initialize);
        AddProducts(initialize);

        //display menu options for the customer
        bool operationsLoop = true;
        do
        {
            Console.WriteLine("E-Commerce");
            Console.WriteLine("1.CustomerRegistration");
            Console.WriteLine("2.Login");
            Console.WriteLine("3.Exit");

            //ask the customer to select option from the diplayed menu
            Console.WriteLine("Enter your choice: ");
            int choice = int.Parse(Console.ReadLine()!);

            //switch statements
            switch (choice)
            {
                case 1:
                    initialize.Registration();
                    break;
                case 2:
                    initialize.Login();
                    break;
                case 3:
                    operationsLoop = false;
                    break;
                default:
                    Console.WriteLine("Unknown choice!");
                    break;  
            }
        } while (operationsLoop);
        
    }

    static void AddCustomers(BusinessLogic logic)
    {
        logic.AddCustomers(new CustomerDetails("Ravi", "Chennai", "988585888", 50000, "ravi@gmail.com"));
        logic.AddCustomers(new CustomerDetails("Baskaran", "Chennai", "9885855757", 60000, "baskaran@gmail.com"));
    }

    //initialize products lists
    static void AddProducts(BusinessLogic logic)
    {
        logic.AddProducts(new ProductDetails("Mobile(Samsung)", 10, 10000, 3));
        logic.AddProducts(new ProductDetails("Tablet(Lenovo)", 5, 15000, 2));
        logic.AddProducts(new ProductDetails("Camara(Sony)", 3, 20000, 4));
        logic.AddProducts(new ProductDetails("iPhone", 5, 50000, 6));
        logic.AddProducts(new ProductDetails("Laptop(Lenovo i3)", 3, 40000, 3));
        logic.AddProducts(new ProductDetails("HeadPhone(Boat)", 5, 1000, 2));
        logic.AddProducts(new ProductDetails("Speakers(Boat)", 4, 500, 2));
    }

    //initialize orders list
    static void AddOrdes(BusinessLogic logic)
    {
        logic.AddOrder(new OrderDetails("CID3001", "PID2001", 20000, DateTime.Now, 2, OrderStatus.Ordered));
        logic.AddOrder(new OrderDetails("CID3002", "PID2003", 40000, DateTime.Now, 2, OrderStatus.Ordered));
    }
}