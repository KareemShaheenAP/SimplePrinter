namespace SimplePrinter
{
    public class Invoice : IPrinter
    {
        public int InvoiceNumber { get; set; }

        public Invoice(int invoiceNumber)
        {
            InvoiceNumber = invoiceNumber;
        }

        public void Print()
        {
            Console.WriteLine($"Printing Invoice #{InvoiceNumber}");
        }
    }
}
