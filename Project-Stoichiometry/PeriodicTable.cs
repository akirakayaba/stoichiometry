//Name:- Raghav Dhawan & Rahul Krishna Anilkumar Vihar 
// FileName & Purpose:- Periodictable.cs This is a main class that depicts a Molecule

using CsvHelper;
using CsvHelper.Configuration;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;

namespace StoichiometryLibrary
{
    public static class PeriodicTable
    {
        //List of type Elements returned from CSV
        private static readonly List<IElement> elements = new List<IElement>();
        static PeriodicTable()
        {
            try
            {
                //Using CSv Helper 
                //Getting the thing we need from the attributes in element.cs
                var config = CsvConfiguration.FromAttributes<Element>();
                //Making a stream Reader
                using (var reader = new StreamReader("PeriodicTableCSV.csv"))
                using (var csv = new CsvReader(reader, config))
                {
                    //Putting it in the List
                    elements = csv.GetRecords<Element>().Cast<IElement>().ToList();
                }
            }
            //Catching any exeptions
            catch (Exception ex)
            {
              
            }
        }
        public static IEnumerable<IElement> Elements => elements;
    }

}
