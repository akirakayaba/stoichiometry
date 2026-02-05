//Name:- Raghav Dhawan & Rahul Krishna Anilkumar Vihar 
// FileName & Purpose:- ELement This is an hidden class that inherits from IMolecularElement.cs

//using statements 
using CsvHelper;
using CsvHelper.Configuration.Attributes;
using System.Globalization;
using System.Xml.Linq;

namespace StoichiometryLibrary
{
    //Using Attributes i.e Extra info for compiler
    [Delimiter(",")]
    [CultureInfo("InvariantCulture")]
    internal class Element : IMolecularElement
    {
        //Data members with attributes
        [Name("symbol")]
        public string Symbol { get; set; } = "";

        [Name("name")]
        public string Name { get; set; } = "";

        [Name("number")]
        public ushort AtomicNumber { get; set; }

        [Name("atomic_mass")]
        public double AtomicMass { get; set; }

        [Name("period")]
        public ushort Period { get; set; }

        [Name("group")]
        public ushort Group { get; set; }

        //Multiplier has a default value and an Ignore attribute since it is not in the CSV File
        // and it  tells the CSV Reader to not try to read it in 
        [Ignore]public ushort Multiplier { get; set; } = 1;

        //default ctor
        public Element()
        {
            
        }
        //Parameterized constructor
        internal Element(
            string symbol,
            string name,
            ushort atomicNumber,
            double atomicMass,
            ushort period,
            ushort group,
            ushort multiplier)
        {
            Symbol = symbol;
            Name = name;
            AtomicNumber = atomicNumber;
            AtomicMass = atomicMass;
            Period = period;
            Group = group;
            Multiplier = multiplier;
        }
        //A list of elements 
        private static readonly List<IElement> elements = new();

        //AN ctor or the multipler which will be used in Molecule.cs
        internal Element(IElement sourceElement, ushort multiplier)
        {
            Symbol = sourceElement.Symbol;
            Name = sourceElement.Name;
            AtomicNumber = sourceElement.AtomicNumber;
            AtomicMass = sourceElement.AtomicMass;
            Period = sourceElement.Period;
            Group = sourceElement.Group;
            Multiplier = multiplier;
        }



    }
}
