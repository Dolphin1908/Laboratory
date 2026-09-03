using System;
using System.Collections.Generic;
using System.Text;

namespace Chemistry.Features.Compounds.Models
{
    public class SimulatorVisualData
    {
        public string SolidColorHex { get; set; } = "#FFFFFF"; // Màu sắc của chất rắn (hex)
        public string AqueousColorHex { get; set; } = "#FFFFFF"; // Màu sắc của dung dịch (hex)

        public Dictionary<double, string> PhColorTransitions { get; set; } = new(); // Bản đồ chuyển màu theo pH (key: pH, value: hex color)
    }
}
