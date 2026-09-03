using System;
using System.Collections.Generic;
using System.Text;

using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Chemistry.Features.Compounds.Models
{
    public class CompoundModel
    {
        // --- ĐỊNH DANH & TIÊU CHUẨN QUỐC TẾ ---
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Name { get; set; } = string.Empty;
        public string IupacName { get; set; } = string.Empty;               // Tên IUPAC (International Union of Pure and Applied Chemistry)
        public string Formula { get; set; } = string.Empty;
        public List<string> CommonNames { get; set; } = new();
        public string CasNumber { get; set; } = string.Empty;               // Số CAS (Chemical Abstracts Service)
        public string Smiles { get; set; } = string.Empty;                  // Chuỗi SMILES (Simplified Molecular Input Line Entry System)

        // --- PHÂN LOẠI ---
        public List<CompoundType> Types { get; set; } = new();

        // --- TÍNH CHẤT VẬT LÝ ---
        public PhysicalState State { get; set; } = PhysicalState.Unknown;
        public double MolarMass { get; set; } = 0.0;                        // Khối lượng mol (g/mol)
        public double? Density { get; set; }                                // Khối lượng riêng (g/cm³ hoặc kg/m³)
        public double? MeltingPoint { get; set; }                           // Nhiệt độ nóng chảy (°C hoặc K)
        public double? BoilingPoint { get; set; }                           // Nhiệt độ sôi (°C hoặc K)
        public double? SolubilityInWater { get; set; }                      // Độ hòa tan trong nước (g/100mL ở 20°C)
        public string Odor { get; set; } = string.Empty;                    // Mùi vị (VD: Không mùi, Hắc, Mùi trứng thối)

        // --- TÍNH CHẤT HÓA HỌC & NHIỆT ĐỘNG LỰC HỌC ---
        public double? PhLevel { get; set; }                                // Độ pH mặc định (nếu là dung dịch chuẩn)
        public double? EnthalpyOfFormation { get; set; }                    // Nhiệt tạo thành chuẩn (ΔH_f) - kJ/mol (Dùng để xét phản ứng thu/tỏa nhiệt)
        public double? StandardEntropy { get; set; }                        // Entropy chuẩn (S°) - J/(mol·K)
        public double? ElectronegativityDelta { get; set; }                 // Độ chênh lệch âm điện (xác định loại liên kết)

        // --- DỮ LIỆU ENGINE MÔ PHỎNG (LAB SIMULATOR) ---
        public ThermodynamicData Thermodynamics { get; set; } = new();
        public AqueousData AqueousProperties { get; set; } = new();
        public SimulatorVisualData Visuals { get; set; } = new();

        // --- AN TOÀN & ĐỘC TÍNH ---
        public SafetyData HazardInfo { get; set; } = new();                 // Thông tin cảnh báo, nguy hiểm, biện pháp phòng ngừa
        public string Description { get; set; } = string.Empty;             // Mô tả chi tiết về hợp chất, tính chất, ứng dụng, cảnh báo
        public List<string> Applications { get; set; } = new();             // Danh sách các ứng dụng phổ biến của hợp chất

        // --- THÀNH PHẦN NGUYÊN TỐ ---
        public List<ElementComponent> Components { get; set; } = new();     // Danh sách các thành phần nguyên tố trong hợp chất
    }
}
