enum OrderStatus
{
    Ordered,
    Cancelled
}
class OrderDetails
{
    public string? OrderID { get; }
    public string? CustomerID { get; }
    public string? ProductID { get; }
    public decimal TotalPrice { get; set; }
    public DateTime PurchaseDate { get; set; }
    public int Quantity { get; set; }
    public OrderStatus Status { get; set; }
    private static int incrementor = 1001;

    //Initialization of the order fields
    public OrderDetails(string custid, string productid, decimal totalprice, DateTime purchasedate, int quantity,OrderStatus status)
    {
        OrderID = "OID" + incrementor;
        incrementor++;
        CustomerID = custid;
        ProductID = productid;
        TotalPrice = totalprice;
        PurchaseDate = purchasedate;
        Status = status;
        Quantity = quantity;
    }

}