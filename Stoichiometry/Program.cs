//Name:- Raghav Dhawan & Rahul Krishna Anilkumar Vihar 
// FileName & Purpose:- Program.cs This is the client side 
using StoichiometryLibrary;
using System.ComponentModel.DataAnnotations;

namespace Stoichiometry
{
    internal class Program
    {
        static void Main(string[] args)
        {
           //Intro statement
            Console.WriteLine("Welcome to Stoichiometery By Raghav Dhawan, and Rahul");
            //string of inputs
            string[] inputs;
            //getting the inputs from args in cmd
            if (args.Length > 0)inputs = args;
            else
            {
                string line = Console.ReadLine() ?? "";
                inputs = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            }
            if (inputs.Length == 0)
            {
                Console.WriteLine("No arguments were provided. Use /? for usage info.");
                return;
            }
            // running thru the inputs and validating against commands
            foreach (var input in inputs)
            {
                //File Handling Case
                if (input.StartsWith("/f:", StringComparison.OrdinalIgnoreCase))
                {
                    string path = input.Substring(3).Trim('"'); 
                    //sanitary check
                    if (!File.Exists(path))
                    {
                        Console.WriteLine($"Error: File not found: {path}");
                        return;
                    }
                    //Reading the formulas into an array
                    string[] formulas = File.ReadAllLines(path);
                        
                    //Printing the Mass for the formulas
                    foreach (var formula in formulas)
                    {
                        if (!string.IsNullOrWhiteSpace(formula))
                            Printer.print_mass(formula.Trim());
                    }

                    return;
                }

                /*need to validate here before printing*/
                //Help Command executed by a method ina  helper file
                else if (input == "/?") Printer.print_info();
                //table command executed by a method in a helper file
                else if (input == "/t") Printer.print_table();
                //if none of the above assume its a formula
                else Printer.print_mass(input);
            }
        }
    }
}
