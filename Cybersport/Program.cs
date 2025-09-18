using Cybersport;
class Program
{
    public static void Main(string[] args)
    {
        List<CyberMan> list = new List<CyberMan>();
        using (StreamReader r = new StreamReader("Cybers.txt"))
        {
            string line = "";
            while((line = r.ReadLine()) != null)
            {
                string[] parts = line.Split(" ");
                if (parts[0] == "Nick") continue;
                list.Add(new CyberMan(parts));
            }
        }
        Console.WriteLine("-------------------------");
        foreach(var d in list)
        {
            Console.WriteLine(d.ToString());
            Console.WriteLine("-------------------------");
        }
    }
}