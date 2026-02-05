//Name:- Raghav Dhawan & Rahul Krishna Anilkumar Vihar 
// FileName & Purpose:- IMolecular ELement. adding the multipler field
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StoichiometryLibrary
{
    //This interface Inherits from IElement.cs adding an extra field which is multipler which
    //indicates the number of atoms
    public interface IMolecularElement : IElement
    {
        ushort Multiplier { get; }  
    }
}
