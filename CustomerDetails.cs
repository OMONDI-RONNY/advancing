class CustomerDetails
{
    public string? CustomerID { get; }
    public string? CustomerName { get; }
    public string? City { get; }
    public string? MobileNumber { get; }
    public decimal WalletBalance { get; set; }
    public string? EmailID { get; }
    private static int incrementor = 3001;

    //Initialize the fields using constructor
    public CustomerDetails(string custname, string city, string mobile, decimal walletbal, string email)
    {
        CustomerID = "CID" + incrementor;
        incrementor++;
        CustomerName = custname;
        City = city;
        MobileNumber = mobile;
        EmailID = email;
    }
    //This method updates the wallet balance
    public void WalletRecharge(decimal amount)
    {
        WalletBalance += amount;
    }
    //This method deduct balance from the customer wallet
    public void DeductBalance(OrderDetails order)
    {
        WalletBalance = WalletBalance - order.TotalPrice;
    }
}