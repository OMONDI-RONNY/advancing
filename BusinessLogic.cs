class BusinessLogic
{
    List<CustomerDetails> customers = new List<CustomerDetails>();
    List<OrderDetails> orders = new List<OrderDetails>();
    List<ProductDetails> products = new List<ProductDetails>();

    //This method adds the customers,orders,products to list
    public void AddCustomers(CustomerDetails customer)
    {
        customers.Add(customer);
    }

    public void AddOrder(OrderDetails order)
    {
        orders.Add(order);
    }

    public void AddProducts(ProductDetails product)
    {
        products.Add(product);
    }

    //This method is for registation
    public void Registration()
    {
        Console.WriteLine("Register with us");
        Console.WriteLine("Enter your name:  ");
        string customerName = Console.ReadLine()!;
        Console.WriteLine("Enter your city:  ");
        string city = Console.ReadLine()!;
        Console.WriteLine("Enter your mobile number:  ");
        string mobile = Console.ReadLine()!;
        Console.WriteLine("Enter your wallet balance:  ");
        decimal walletbalance = decimal.Parse(Console.ReadLine()!);
        Console.WriteLine("Enter your email:  ");
        string email = Console.ReadLine()!;

        //create customer object
        CustomerDetails customer = new CustomerDetails(customerName, city, mobile, walletbalance, email);
        AddCustomers(customer);
        Console.WriteLine("You have been succesfully registered your customer ID: {0}", customer.CustomerID);
    }

    //Login method
    public void Login()
    {
        Console.WriteLine("Enter your customer ID:  ");
        string customerID = Console.ReadLine()!;

        //check if the customer ID exists
        CustomerDetails? customer = customers.Find(c => c.CustomerID == customerID);
        if (customer != null)
        {
            //Displays submenu
            bool operationsLoop = true;
            do
            {
                Console.WriteLine("a.Purchase");
                Console.WriteLine("b.OrderHistory");
                Console.WriteLine("c.CancelOrder");
                Console.WriteLine("d.WalletBalance");
                Console.WriteLine("e.WalletRecharge");
                Console.WriteLine("f.Exit");

                //user can select options through the switch statemetents
                Console.WriteLine("Enter your choice:  ");
                char choice = char.Parse(Console.ReadLine()!);

                switch (choice)
                {
                    case 'a':
                        DisplayProducts(customer);
                        break;
                    case 'b':
                        Console.WriteLine("orderhistory");
                        break;
                    case 'c':
                        Console.WriteLine("cancel order");
                        break;
                    case 'd':
                        Console.WriteLine("wallet balance");
                        break;
                    case 'e':
                        Console.WriteLine("wallet recharge");
                        break;
                    case 'f':
                        operationsLoop = false;
                        break;
                    default:
                        Console.WriteLine("Unknown");
                        break;
                }
            } while (operationsLoop);

        }
        else
        {
            Console.WriteLine("Invalid Customer ID");
        }
    }

    //displays available products to the user
    public void DisplayProducts(CustomerDetails customer)
    {
        Console.WriteLine("Available products");
        Console.WriteLine("{0,-10}{1,-15}{2,-20}{3,-25}{4,30}", "Product ID", "Product Name", "Price", "Shipping Duration", "Stock");
        foreach (ProductDetails product in products)
        {
            Console.WriteLine("{0,-10}{1,-15}{2,-20}{3,-25}{4,-30}", product.ProductID, product.ProductName, product.Price, product.ShippingDuration, product.Stock);
        }

        Console.WriteLine("Enter your product ID: ");
        string productid = Console.ReadLine()!;

        ProductDetails? selectedProduct = products.Find(p => p.ProductID == productid);
        if (selectedProduct != null)
        {
            Console.WriteLine("Enter count you wish to purchase: ");
            int count = int.Parse(Console.ReadLine()!);
            if (selectedProduct.Stock >= count)
            {
                decimal totalCost = (count * selectedProduct.Price) + 50;
                if (customer.WalletBalance >= totalCost)
                {
                    customer.WalletBalance -= totalCost;
                    selectedProduct.Stock -= count;

                    //add the order details to the order list
                    OrderDetails customerorders = new OrderDetails(customer.CustomerID, productid, totalCost, DateTime.Now, count, OrderStatus.Ordered);
                    AddOrder(customerorders);
                    Console.WriteLine("Order placed succesfully. Order ID: {0}", customerorders.OrderID);
                    Console.WriteLine("Your Order will be delivered on {0}", customerorders.PurchaseDate.AddDays(selectedProduct.ShippingDuration).ToShortDateString());
                }
                else
                {
                    Console.WriteLine("Insufficient wallet balance. Please recharge your wallet and do the purchase again");
                }
            }
            else
            {
                Console.WriteLine("Required count not available. Current availability is {0}", selectedProduct.Stock);
            }
        }
        else
        {
            Console.WriteLine("Invalid Product ID");
        }
    }
}