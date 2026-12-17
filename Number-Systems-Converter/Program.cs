using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Enter the number:");
        string num = Console.ReadLine();

        Console.WriteLine("Enter the source base ( 2,8,10,16 ):");
        int sourcebase = int.Parse(Console.ReadLine());

        Console.WriteLine("Enter the target base ( 2,8,10,16 ):");
        int targetbase = int.Parse(Console.ReadLine());

        bool valid = true;

        for(int i=0; i < num.Length; i++)
        {
            char c = char.ToUpper(num[i]);

            int decnum = -1;
            if(c >= '0' && c <= '9')
            {
                decnum = c - '0';
            }

            else if (c >= 'A' && c <= 'F')
            {
                 decnum = c - 'A' + 10;

            }

            else
            {
                Console.WriteLine("invald number");
                valid =false ;
            }

        }        


    }
}