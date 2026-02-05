//Name:- Raghav Dhawan & Rahul Krishna Anilkumar Vihar 
// FileName & Purpose:- Printer.cs This is a helper class to break down into easier to read componenets 

using StoichiometryLibrary;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Stoichiometry
{
    public static class Printer
    {
        //this is the implementatiob for the Help  command
        public static void print_info() {
            Console.WriteLine(" Stoichiometry[/?][formulas][/ t][/ f:filepath]");
            Console.WriteLine();
            Console.WriteLine(" formulas       Specifies one or more white-space delimited molecular formulae for which to compute the molecular mass.");
            Console.WriteLine(" /?             Displays usage information.");
            Console.WriteLine(" /t             Lists the elements in the periodic table.");
            Console.WriteLine(" /f:filepath    Computes the molecular mass for each formula in the file 'filepath'.");
            Console.WriteLine("                filepath Specifies a text file containing molecular formulas, one per line.");
        }
        //this is the implementation for the print table command
        public static void print_table() {

            Console.WriteLine(
                $"  {"Atomic #",-10} {"Symbol",-8} {"Name",-15} {"Mass",12} {"Period",10} {"Group",10}"
            );
            Console.WriteLine(
                $"  {"--------",-10} {"------",-8} {"----",-15} {"----",12} {"------",10} {"-----",10}"
            );
            //priting the table
            foreach (IElement e in PeriodicTable.Elements)
            {
                Console.WriteLine(
                    $"  {e.AtomicNumber,-10} {e.Symbol,-8} {e.Name,-15} {e.AtomicMass,12} {e.Period,10} {e.Group,10}"
                );
            }
        }
        // Printing the mass for the Forumulas
        public static void print_mass(string compound) {
            //var m = new Molecule(_user_input);
            var m = new Molecule(compound);
            if (!m.Valid)
            {
                Console.WriteLine($" Error: '{compound}' is not a valid chemical formula.");
                return;
            }
            //var m = new Molecule("(NH4)2SO4");
            var comp = m.GetComposition();
            var mass = m.CalcMass();

            Console.WriteLine($" {m.Formula} has a mass of {mass}");
            Console.WriteLine();
            foreach (var e in comp)
            {
                Console.WriteLine($"    {e.Symbol,-2} ({e.Name + ')',-10}       {e.AtomicMass,-1} × {e.Multiplier} = {(e.AtomicMass * e.Multiplier)}");
            }
            Console.WriteLine();
        }
    }
}
