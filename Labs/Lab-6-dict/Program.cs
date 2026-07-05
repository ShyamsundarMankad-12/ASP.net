namespace Lab_6_dict
{
    internal class Program
    {
        static Dictionary<int, Student> students = new Dictionary<int,Student>();
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }
        public static void addStu()
        {
            Console.WriteLine("Enter name,id and Marks of Maths , Physics , Chemistry");
            String name = Console.ReadLine(); ;
            int id  = Convert.ToInt32(Console.ReadLine());
            int math = Convert.ToInt32(Console.ReadLine());
            int phy = Convert.ToInt32(Console.ReadLine()); 
            int chem = Convert.ToInt32(Console.ReadLine());
            students.Add(id , new Student(name,id, math, phy, chem));
        }
        public static void report()
        {
            int total = 0;
            foreach (KeyValuePair<int,Student> s in students)
            {
                total+= s.Value.phy
            }
        }
    }
}
