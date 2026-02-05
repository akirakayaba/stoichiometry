//Name:- Raghav Dhawan & Rahul Krishna Anilkumar Vihar 
// FileName & Purpose:- Molecule.cs This is a main class that depicts a Molecule
using System.Runtime.CompilerServices;
using System.Text;

namespace StoichiometryLibrary
{
   
    public class Molecule
    {
       //Data 
        public string Formula { get; set; } = "";

      
        public bool Valid
        {
            get
            {
                //Function at bottom
                return IsValidFormula(Formula);
            }
        }
        // ctor
        public Molecule()
        {
            Formula = "";
        }

      //single arg ctor
        public Molecule(string formula)
        {
            Formula = formula;
        }

    //Method Name:- IsValidFormula 
    //Purpose:- This checks if the formula is valid 
    // param:- the formula string
        private bool IsValidFormula(string formula)
        {
            //Indicating the formula is invalid it is null or has WhiteSpace and also if the first char is not Uppercase char or a paran
            if (string.IsNullOrWhiteSpace(formula)) { return false; }
            if (!(char.IsUpper(formula[0]) || formula[0] == '(')) { return false; }
            
            //The next few lines would help to let us know if the paranthesis are in perfect pair'()' i.e. no nested and no irregular pair
            //This is a int that track the number of paranthesis we add +1 for '('
            // and subtract 1  if we see a')' so if it is not 0 it is invalid
            int parenDepth = 0;
            for (int i = 0; i < formula.Length; i++)
            {
                if (formula[i] == '(')
                {
                    //adding one if we see the '('
                    parenDepth += 1;
                    //if we see it increments again i.e. <1 that means it is nested so it is not valid as stated
                    if (parenDepth > 1)
                    {
                        return false;
                    }
                }
                else if (formula[i] == ')')
                {
                    //subtracting one 
                    parenDepth -= 1;
                    //if it falls below 0 that means it is nested i.e. false formula
                    if (parenDepth < 0)
                    {
                        return false;
                    }
                }
            }
            //if not 0 not valid 
            if (parenDepth != 0)
            {
                return false;
            }
            
            //The method was too long to seperated the validation and the parsing logic
            try
            {
                var elements = ParseFormula(formula);
                return true;
            }
            catch
            {
                return false;
            }
        }

         //This method is a part of the isValidFormulavalue and mainly does the parsing
         //param the method string
         //returns a dictionary which has the element name as a string and the multiplier as a 
        private Dictionary<string, int> ParseFormula(string formula)
        {
            //Making nwe dictionary to hold the value 
            Dictionary<string, int> elementsInFormula = new Dictionary<string, int>();

            // We used the Iterating approach rather than the Regex one this int is for a "pointer" to current index
            int stringIndex = 0;

            //Running loop until we reach the end
            while (stringIndex < formula.Length)
            {
                // Parse regular element (e.g., Na, Cl, Ca2)
                if (char.IsUpper(formula[stringIndex]))
                {
                    //This string will represent the element
                    string elementSymbol = "";
                    int multiplier = 1;
                    //adding the element to the string
                    elementSymbol += formula[stringIndex];
                    //moving to the next char
                    stringIndex++;

                    //Checking if it is lower if yes it is the same element
                    while (stringIndex < formula.Length && char.IsLower(formula[stringIndex]))
                    {
                        elementSymbol += formula[stringIndex];
                        stringIndex++;
                    }
                    //Looking in the periodic table that if the element even exists or not 
                    var element = PeriodicTable.Elements.FirstOrDefault(e => e.Symbol == elementSymbol);
                    if (element == null)
                    {
                        throw new InvalidOperationException($"Unknown element: {elementSymbol}");
                    }

                    //Checking for multipliers
                    if (stringIndex < formula.Length && char.IsDigit(formula[stringIndex]))
                    {
                        multiplier = 0;
                        //checking if its a double digit 
                        while (stringIndex < formula.Length && char.IsDigit(formula[stringIndex]))
                        {
                            multiplier = (multiplier * 10) + (formula[stringIndex] - '0');
                            stringIndex++;
                        }
                    }
                    // If the Element already exists in the Dictionary only add the multipler other all the info
                    if (elementsInFormula.ContainsKey(elementSymbol))
                    {
                        elementsInFormula[elementSymbol] += multiplier;
                    }
                    else
                    {
                        elementsInFormula[elementSymbol] = multiplier;
                    }
                }
             // This is the second valid case starting with '('
                else if (formula[stringIndex] == '(')
                {
                    //moving to next index
                    stringIndex++;
                    // new D.S
                    Dictionary<string, int> groupElements = new Dictionary<string, int>();
                    //Sanity Checks 
                    if (stringIndex >= formula.Length)
                        throw new InvalidOperationException("Empty parentheses");

                    if (!char.IsUpper(formula[stringIndex]))
                        throw new InvalidOperationException("Parentheses must contain elements");

                    //Runnin a loop till we hit ')'
                    while (stringIndex < formula.Length && formula[stringIndex] != ')')
                    {
                        //If The first element if not Uppercase it is not valid
                        if (!char.IsUpper(formula[stringIndex]))
                            throw new InvalidOperationException("Invalid character in parentheses");

                        // New string to hold the element
                        string elementSymbol = "";
                        //adding the symbol
                        elementSymbol += formula[stringIndex];
                        //moving to the next char
                        stringIndex++;

                        //same check we did above i.e. same element if Upprcase followed by LowerCase
                        while (stringIndex < formula.Length && char.IsLower(formula[stringIndex]))
                        {
                            elementSymbol += formula[stringIndex];
                            stringIndex++;
                        }
                        //Validating against the periodic table
                        var element = PeriodicTable.Elements.FirstOrDefault(e => e.Symbol == elementSymbol);
                        if (element == null)
                        {
                            throw new InvalidOperationException($"Unknown element: {elementSymbol}");
                        }
                        //Checking for multiplier
                        int multiplier = 1;
                        if (stringIndex < formula.Length && char.IsDigit(formula[stringIndex]))
                        {
                            multiplier = 0;
                            while (stringIndex < formula.Length && char.IsDigit(formula[stringIndex]))
                            {
                                multiplier = (multiplier * 10) + (formula[stringIndex] - '0');
                                stringIndex++;
                            }
                        }

                        //adding to the Dicitonary
                        if (groupElements.ContainsKey(elementSymbol))
                            groupElements[elementSymbol] += multiplier;
                        else
                            groupElements[elementSymbol] = multiplier;
                    }
                    //another sanity check otherwise infinte loop
                    if (stringIndex >= formula.Length || formula[stringIndex] != ')')
                        throw new InvalidOperationException("Unclosed parenthesis");

                    //Since there can be a multipler after the ')' we need to make sure to add any multipleri to the entire group


                    int groupMultiplier = 1;
                    stringIndex++; // move past ')'

                    if (stringIndex < formula.Length && char.IsDigit(formula[stringIndex]))
                    {
                        groupMultiplier = 0;
                        while (stringIndex < formula.Length && char.IsDigit(formula[stringIndex]))
                        {
                            groupMultiplier = (groupMultiplier * 10) + (formula[stringIndex] - '0');
                            stringIndex++;
                        }
                    }
                    //adding to the dictionary
                    foreach (var kvp in groupElements)
                    {
                        int total = kvp.Value * groupMultiplier;

                        if (elementsInFormula.ContainsKey(kvp.Key))
                            elementsInFormula[kvp.Key] += total;
                        else
                            elementsInFormula[kvp.Key] = total;
                    }
                }
                else
                {
                    throw new InvalidOperationException("Invalid character in formula");
                }
            }

            return elementsInFormula;
        }

   //Method to calculate mass of an element returns mass as a double
        public double CalcMass()
        {
            //checking if valid
            if (!Valid)
                throw new InvalidOperationException("Invalid Chemical Formula");
            //getting the "ingreadients" of the Molecule
            var composition = GetComposition();
            //mass of the molecule
            double totalMass = 0.0;
            //running thru the loop and adding mass
            foreach (var element in composition)
            {
                totalMass += element.AtomicMass * element.Multiplier;
            }

            return totalMass;
        }

     // Metthod to get the composition of the molecule which is the elements and the number of times ther occur
     //returns a list 
        public IEnumerable<IMolecularElement> GetComposition()
        {
            //checkin if valid
            if (!Valid)
                throw new InvalidOperationException("Invalid Chemical Formula");
            //parsin the formula
            var elementsInFormula = ParseFormula(Formula);
            //new D.s for the composiiton
            List<IMolecularElement> composition = new List<IMolecularElement>();

            //Loop verifies if its in the table or not if yes then add tot he DS
            foreach (var kvp in elementsInFormula)
            {
                var element = PeriodicTable.Elements.FirstOrDefault(e => e.Symbol == kvp.Key);
                if (element == null)
                {
                    throw new InvalidOperationException($"Element {kvp.Key} not found in periodic table");
                }
                composition.Add(new Element(element, (ushort)kvp.Value));
            }
            //returns thr composition
            return composition;
        }
    }
}