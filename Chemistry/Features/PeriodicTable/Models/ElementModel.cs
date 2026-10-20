using Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Chemistry.Features.PeriodicTable.Models
{
    public class ElementModel : BaseEntity
    {
        public int ElementId { get; set; }
        public int AtomicNumber { get; set; }
        public string Formula { get; set; }
        public string Name { get; set; }
        public double AtomicMass { get; set; }
        public string CPKColor { get; set; }
        public string RealColorRaw { get; set; }
        public string ElectronConfiguration { get; set; }
        public string? Electronegativity { get; set; }
        public string? AtomicRadius { get; set; }
        public string? IonizationEnergy { get; set; }
        public string? ElectronAffinity { get; set; }
        public string OxidationStates { get; set; }
        public string Phase { get; set; }
        public string? MeltingPoint { get; set; }
        public string? BoilingPoint { get; set; }
        public string Category { get; set; }
        public string? Density { get; set; }
        public string DiscoveryYear { get; set; }
        public int Row { get; set; }
        public int Column { get; set; }
    }
}
