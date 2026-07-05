//Console.WriteLine("Enter a Character:- ");
//char c = Console.ReadKey().KeyChar;
//Console.WriteLine();
//if (char.IsUpper(c))
//    Console.WriteLine($"Toggled Case:-{char.ToLower(c)}");
//else if (char.IsLower(c))
//    Console.WriteLine($"Toggled Case:-{char.ToUpper(c)}");
//else
//    Console.WriteLine("This is not a Alphabet");



//Console.WriteLine("Enter a String :- ");
//String s = Console.ReadLine();
//foreach (char c in s)
//{
//    if (char.IsUpper(c))
//        Console.WriteLine($"Toggled Case:-{char.ToLower(c)}");
//    else if (char.IsLower(c))
//        Console.WriteLine($"Toggled Case:-{char.ToUpper(c)}");
//    else
//        Console.WriteLine("This is not a Alphabet");
//}




//Console.WriteLine("Enter Two String");
//String s1 = Console.ReadLine();
//String s2 = Console.ReadLine();
//if (s1.Contains(s2))
//    Console.WriteLine("S1 is containing 2nd");
//else
//    Console.WriteLine("S1 is not Contaning 2nd");



//int[] arr = new int[5];
//for (int i = 0; i < arr.Length; i++)
//{
//    arr[i] = Convert.ToInt32(Console.ReadLine());
//}
//int max1 = int.MinValue;
//int max2 = int.MinValue;
//foreach (int n in arr)
//{
//    if (n > max1)
//    {
//        max2 = max1;
//        max1 = n;
//    }

//    else if (n > max2)
//        max2 = n;


//}
//Console.WriteLine($"Second Largest :- {max2}");



//int n1 = Convert.ToInt32(Console.ReadLine());
//int n2 = Convert.ToInt32(Console.ReadLine());
//char c = Console.ReadKey().KeyChar;
//if(c == '+')
//{
//    Console.WriteLine($"{n1 + n2}");
//}
//else if (c == '-')
//{
//    Console.WriteLine($"{n1 - n2}");
//}
//else if (c == '*')
//{
//    Console.WriteLine($"{n1 * n2}");
//}
//else if (c == '/')
//{
//    Console.WriteLine($"{n1 / n2}");
//}
//else
//{
//    Console.WriteLine("Not a Valid Choice");
//}


//int[] arr = new int[5];
//int sum = 0;
//for (int i = 0; i < arr.Length; i++)
//{
//    arr[i] = Convert.ToInt32(Console.ReadLine());
//    sum = sum + arr[i];
//}
//Console.WriteLine(sum);


int[] arr = new int[5];
int even = 0;
int odd = 0;
for (int i = 0; i < arr.Length; i++)
{
    arr[i] = Convert.ToInt32(Console.ReadLine());
    if (arr[i] % 2 == 0)
    {
        even++;
    }
    else
    {
        odd++;
    }
}
Console.WriteLine($"Even :-  {even} Odd :- {odd}");


String s = Console.ReadLine();
char c = 












