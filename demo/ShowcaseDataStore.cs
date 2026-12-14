using System.ComponentModel;

namespace Provident.Foundations.Demo.UI;

internal sealed class ShowcaseDataStore
{
    public static ShowcaseDataStore Instance { get; } = new();

    public BindingList<ShowcaseCustomer> Customers { get; } = new();
    public BindingList<ShowcaseWorkOrder> WorkOrders { get; } = new();
    public BindingList<ShowcaseInvoice> Invoices { get; } = new();
    public BindingList<ShowcasePayment> Payments { get; } = new();

    private ShowcaseDataStore()
    {
        Customers.Add(new ShowcaseCustomer { FirstName = "Avery", LastName = "Morgan", Company = "Morgan Properties", Email = "avery@example.com", Phone = "(555) 010-2400", Notes = "Residential customer" });
        Customers.Add(new ShowcaseCustomer { FirstName = "Jordan", LastName = "Lee", Company = "Lee Business Park", Email = "jordan@example.com", Phone = "(555) 010-2412", Notes = "Quarterly service" });
        Customers.Add(new ShowcaseCustomer { FirstName = "Casey", LastName = "Patel", Company = "", Email = "casey@example.com", Phone = "(555) 010-2424", Notes = "New customer" });

        WorkOrders.Add(new ShowcaseWorkOrder { Customer = "Avery Morgan", ServiceDate = DateTime.Today.AddDays(1), ServiceType = "House wash", Price = 325m, Status = "Scheduled", AssignedTo = "Taylor" });
        WorkOrders.Add(new ShowcaseWorkOrder { Customer = "Jordan Lee", ServiceDate = DateTime.Today.AddDays(3), ServiceType = "Commercial exterior", Price = 890m, Status = "In progress", AssignedTo = "Morgan" });
        WorkOrders.Add(new ShowcaseWorkOrder { Customer = "Casey Patel", ServiceDate = DateTime.Today.AddDays(-2), ServiceType = "Driveway cleaning", Price = 145m, Status = "Completed", AssignedTo = "Taylor" });

        Invoices.Add(new ShowcaseInvoice { InvoiceNumber = "INV-1001", Customer = "Avery Morgan", Date = DateTime.Today.AddDays(-5), Total = 325m, Paid = 125m });
        Invoices.Add(new ShowcaseInvoice { InvoiceNumber = "INV-1002", Customer = "Jordan Lee", Date = DateTime.Today.AddDays(-2), Total = 890m, Paid = 0m });
        Payments.Add(new ShowcasePayment { Date = DateTime.Today.AddDays(-1), Customer = "Avery Morgan", Reference = "INV-1001", Amount = 125m, Method = "Card" });
    }
}

internal sealed class ShowcaseCustomer
{
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public string Company { get; set; } = "";
    public string Email { get; set; } = "";
    public string Phone { get; set; } = "";
    public string Notes { get; set; } = "";

    public string FullName => $"{FirstName} {LastName}".Trim();
}

internal sealed class ShowcaseWorkOrder
{
    public string Customer { get; set; } = "";
    public DateTime ServiceDate { get; set; }
    public string ServiceType { get; set; } = "";
    public decimal Price { get; set; }
    public string AssignedTo { get; set; } = "";
    public string Status { get; set; } = "Scheduled";
}

internal sealed class ShowcaseInvoice
{
    public string InvoiceNumber { get; set; } = "";
    public string Customer { get; set; } = "";
    public DateTime Date { get; set; }
    public decimal Total { get; set; }
    public decimal Paid { get; set; }
    public decimal Balance => Total - Paid;
}

internal sealed class ShowcasePayment
{
    public DateTime Date { get; set; }
    public string Customer { get; set; } = "";
    public string Reference { get; set; } = "";
    public decimal Amount { get; set; }
    public string Method { get; set; } = "";
}
