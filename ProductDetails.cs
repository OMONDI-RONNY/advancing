class ProductDetails
{
    public string? ProductID { get; }
    public string? ProductName { get; }
    public int Stock { get; set; }
    public decimal Price { get; }
    public int ShippingDuration { get; set; }
    private static int incrementor = 2001;

    //initialization  of the products details
    public ProductDetails(string productname, int stock, decimal price, int shippingduration)
    {
        ProductID = "PID" + incrementor;
        incrementor++;
        ProductName = productname;
        Stock = stock;
        Price = price;
        ShippingDuration = shippingduration;
    }

}