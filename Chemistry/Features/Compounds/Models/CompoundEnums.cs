using System;
using System.Collections.Generic;
using System.Text;

namespace Chemistry.Features.Compounds.Models
{
    /// <summary>
    /// Phân loại các loại hợp chất hóa học dựa trên tính chất hóa học của chúng.
    /// </summary>
    public enum CompoundType
    {
        Unknown = 0,
        Acid,       // Axit (VD: HCl, H2SO4)
        Base,       // Bazơ (VD: NaOH, KOH)
        Salt,       // Muối (VD: NaCl, KBr)
        Oxide,      // Oxit (VD: CO2, SO2)
        Organic,    // Hữu cơ (VD: CH4, C2H5OH)
        Inorganic,  // Vô cơ (VD: Na2CO3, CaCO3)
        Alloy,      // Hợp kim (VD: Steel, Bronze)
    }

    /// <summary>
    /// Trạng thái vật lý của hợp chất hóa học.
    /// </summary>
    public enum PhysicalState
    {
        Unknown = 0,
        Solid,      // Rắn
        Liquid,     // Lỏng
        Gas,        // Khí
        Aqueous     // Dung dịch nước
    }

    public enum HazardLevel
    {
        Unknown = 0,
        Low,        // Nguy cơ thấp
        Moderate,   // Nguy cơ vừa
        High,       // Nguy cơ cao
        Extreme     // Nguy cơ cực cao
    }

    public enum Solubility
    {
        Unknown = 0,
        Insoluble,      // Không tan
        SlightlySoluble,// Tan ít
        Soluble,        // Tan
        VerySoluble     // Tan nhiều
    }

    public enum SignalWord
    {
        None = 0,
        Warning,        // Cảnh báo
        Danger          // Nguy hiểm
    }
}
