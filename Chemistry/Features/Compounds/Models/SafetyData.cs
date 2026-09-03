using System;
using System.Collections.Generic;
using System.Text;

namespace Chemistry.Features.Compounds.Models
{
    public class SafetyData
    {
        public SignalWord SignalWord { get; set; } = SignalWord.None;       // Cấp độ cảnh báo (Danger, Warning)
        public List<string> HazardStatements { get; set; } = new();         // Mã cảnh báo nguy hiểm H-statements (VD: H220 - Khí cực kỳ dễ cháy)
        public List<string> PrecautionaryStatements { get; set; } = new();  // Mã phòng ngừa P-statements (VD: P210 - Tránh xa nguồn nhiệt)
        public List<string> GhsPictograms { get; set; } = new();            // Danh sách các biểu tượng GHS (Globally Harmonized System)
    }
}
