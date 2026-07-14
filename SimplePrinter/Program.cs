namespace SimplePrinter
{
    public class Program
    {
        static void Main(string[] args)
        {
            var report = new Report("Test Report");
            var invoice = new Invoice(10);

            var reportPrinter = new SimplePrinter<Report>();
            reportPrinter.Print(report);

            var invoicePrinter = new SimplePrinter<Invoice>();
            invoicePrinter.Print(invoice);
        }
    }
}
