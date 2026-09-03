using Chemistry.Features.Compounds.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Text;

namespace Chemistry.Features.Compounds.Main.Supports
{
    public partial class CompoundFilterItem : ObservableObject
    {
        public CompoundType Type { get; set; }
        public string DisplayName { get; set; } = string.Empty;

        [ObservableProperty]
        private bool _isSelected;
    }
}
