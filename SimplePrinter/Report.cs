namespace SimplePrinter
{
    public class Report : IPrinter
    {
        public string Title { get; set; }

        public Report(string title)
        {
            Title = title;
        }

        public void Print()
        {
            Console.WriteLine($"Printing Report: {Title}");
        }
    }
}
