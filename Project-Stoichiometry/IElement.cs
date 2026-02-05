//Name:- Raghav Dhawan & Rahul Krishna Anilkumar Vihar 
// FileName & Purpose:- IElement.cs This is an interface that tells the blueprint of an Elements
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StoichiometryLibrary
{

    public interface IElement
    {
        //Data Members
        string Symbol { get; }
        string Name { get; }
        ushort AtomicNumber { get; }
        double AtomicMass { get; }
        ushort Period { get; }
        ushort Group { get; }   


    }
}
