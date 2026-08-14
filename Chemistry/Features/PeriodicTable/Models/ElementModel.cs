using System;
using System.Collections.Generic;
using System.Text;

namespace Chemistry.Features.PeriodicTable.Models
{
    public record ElementModel
    (
        long Id,
        long AtomicNumber,
        string Formula,
        string Name,
        double AtomicMass,
        string CPKColor,
        string RealColorRaw,
        string ElectronConfiguration,
        string? Electronegativity,
        string? AtomicRadius,
        string? IonizationEnergy,
        string? ElectronAffinity,
        string OxidationStates,
        string Phase,
        string? MeltingPoint,
        string? BoilingPoint,
        string Category,
        string? Density,
        string DiscoveryYear,
        long Row,
        long Column
    );
}
