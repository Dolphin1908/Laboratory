using System;
using System.Collections.Generic;
using System.Text;

namespace Chemistry.Features.Compounds.Models
{
    public class AqueousData
    {
        public double? SolubilityProductConstant { get; set; }  // Ksp (tích số tan) trong mol²/L²
        public double? AcidDissociationConstant { get; set; }   // Ka (hằng số phân ly axit) trong mol/L
        public double? BaseDissociationConstant { get; set; }   // Kb (hằng số phân ly bazơ) trong mol/L
        public double? VantHoffFactor { get; set; }             // i (hệ số Vant Hoff, số ion tạo ra từ một phân tử hòa tan)
    }
}
