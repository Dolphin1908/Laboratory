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
        public required string Formula { get; set; }
        public required string Name { get; set; }
        public double AtomicMass { get; set; }
        public required string CPKColor { get; set; }
        public required string RealColorRaw { get; set; }
        public required string ElectronConfiguration { get; set; }
        public string? Electronegativity { get; set; }
        public string? AtomicRadius { get; set; }
        public string? IonizationEnergy { get; set; }
        public string? ElectronAffinity { get; set; }
        public required string OxidationStates { get; set; }
        public required string Phase { get; set; }
        public string? MeltingPoint { get; set; }
        public string? BoilingPoint { get; set; }
        public required string Category { get; set; }
        public string? Density { get; set; }
        public required string DiscoveryYear { get; set; }
        public int Row { get; set; }
        public int Column { get; set; }
    }
}
