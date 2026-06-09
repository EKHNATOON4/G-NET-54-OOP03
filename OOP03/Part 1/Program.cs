namespace OOP03;

class Program
{
    static void Main(string[] args)
    {
        #region Q1

        Console.WriteLine("\t\tQUESTION 01");

        Console.WriteLine("a) Composition\nb) Association\nc) Inheritance\nd) Aggregation\ne) Dependency");
        
        Console.WriteLine(new string('-', 70));

        #endregion

        #region Q2

        Console.WriteLine("\t\tQUESTION 02");

        Console.WriteLine("a) Yes, child class can access a protected field\n" +
                          "no, through an object instance outside is inaccessible");

        Console.WriteLine("\nb) protected internal --> accessible if same accessible or derived class\n" +
                          "private protected --> accessible if same accessible and derived class ");


        Console.WriteLine("\nc) Class --> prevents inheritance\n" +
                          "method --> prevents overriding");

        Console.WriteLine("\nd) yes, because it prevents only inheritance");
        
        Console.WriteLine(new string('-', 70));
        #endregion
    }
}