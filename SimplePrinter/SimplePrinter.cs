namespace SimplePrinter
{
    public class SimplePrinter<T> where T : IPrinter
    {
        public void Print(T item)
        {
            item.Print();
        }
    }
}
