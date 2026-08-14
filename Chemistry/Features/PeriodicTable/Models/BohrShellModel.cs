using System;
using System.Collections.Generic;
using System.Text;

namespace Chemistry.Features.PeriodicTable.Models
{
    public class BohrShellModel
    {
        public int ShellLevel { get; set; }       // Lớp (1, 2, 3...)
        public double Diameter { get; set; }      // Đường kính quỹ đạo
        public List<double> ElectronAngles { get; set; } = new(); // Danh sách góc của các hạt e-
        public string SpinDuration { get; set; } = "0:0:5"; // Thời gian quay 1 vòng (Mặc định 5s)
    }
}
