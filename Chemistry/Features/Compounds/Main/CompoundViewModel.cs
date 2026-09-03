using Chemistry.Features.Compounds.Main.Supports;
using Chemistry.Features.Compounds.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace Chemistry.Features.Compounds.Main
{
    public class CompoundViewModel : ObservableObject
    {
        public ObservableCollection<CompoundFilterItem> CompoundFilters { get; }

        public CompoundViewModel()
        {
            CompoundFilters = new ObservableCollection<CompoundFilterItem>
            {
                new CompoundFilterItem { Type = CompoundType.Acid, DisplayName = "Axit (VD: HCl, H2SO4)" },
                new CompoundFilterItem { Type = CompoundType.Base, DisplayName = "Bazơ (VD: NaOH, KOH)" },
                new CompoundFilterItem { Type = CompoundType.Salt, DisplayName = "Muối (VD: NaCl, KBr)" },
                new CompoundFilterItem { Type = CompoundType.Oxide, DisplayName = "Oxit (VD: CO2, SO2)" },
                new CompoundFilterItem { Type = CompoundType.Organic, DisplayName = "Hữu cơ (Organic)" },
                new CompoundFilterItem { Type = CompoundType.Inorganic, DisplayName = "Vô cơ (Inorganic)" },
                new CompoundFilterItem { Type = CompoundType.Alloy, DisplayName = "Hợp kim (Alloy)" }
            };
        }
    }
}
