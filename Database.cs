namespace ModularMonolith.Database
{
    public class Database
    {
        public static void Connect()
        {
            Console.WriteLine("Connected to database!");
        }
        public static string ProvideData(int seed)
        {
            byte[] data = new byte[64];
            new Random(seed).NextBytes(data);
            return string.Join(',', data);
        }
    }
}
