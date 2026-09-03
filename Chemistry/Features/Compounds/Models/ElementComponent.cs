using Chemistry.Features.PeriodicTable.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Chemistry.Features.Compounds.Models
{
    /// <summary>
    /// Đại diện cho một thành phần nguyên tố trong hợp chất hóa học.
    /// VD trong hợp chất H2O: ElementSymbol = "H", Quantity = 2
    /// </summary>
    public class ElementComponent
    {
        public ElementModel Element { get; set; } = default!;  // Tham chiếu đến nguyên tố trong bảng tuần hoàn
        public int Quantity { get; set; }                   // Số lượng nguyên tử của nguyên tố trong hợp chất
    }
}