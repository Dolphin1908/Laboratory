using System;
using System.Collections.Generic;
using System.Text;

namespace Chemistry.Features.Compounds.Models
{
    public class ThermodynamicData
    {
        public double? StandardEnthalpyOfFormation { get; set; }    // ΔHf° trong kJ/mol
        public double? StandardGibbsFreeEnergy { get; set; }        // ΔGf° trong kJ/mol
        public double? StandardEntropy { get; set; }                // S° trong J/(mol·K)
        public double? HeatCapacity { get; set; }                   // Cp trong J/(mol·K)
    }
}
