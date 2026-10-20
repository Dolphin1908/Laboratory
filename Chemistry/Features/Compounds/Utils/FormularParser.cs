using Chemistry.Features.Compounds.Models;
using Chemistry.Features.PeriodicTable.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using System.Linq; // Bắt buộc phải có để dùng FirstOrDefault

namespace Chemistry.Features.Compounds.Utils
{
    /// <summary>
    /// Công cụ xử lý và tách công thức hóa học thành các thành phần cơ bản.
    /// </summary>
    public static class FormularParser
    {
        public static List<ElementComponent> Parse (string formula, IEnumerable<ElementModel>allElements)
        {
            var components = new List<ElementComponent>();

            if (string.IsNullOrWhiteSpace(formula) || allElements == null)
            {
                return components;
            }

            // Pattern giải thích:
            // ([A-Z][a-z]*) : Bắt ký hiệu hóa học (Bắt buộc 1 chữ hoa, theo sau là 0 hoặc nhiều chữ thường) -> Group 1
            // (\d*)         : Bắt số lượng (0 hoặc nhiều chữ số) -> Group 2
            string pattern = @"([A-Z][a-z]*)(\d*)";

            Regex regex = new Regex(pattern);
            MatchCollection matches = regex.Matches(formula);

            foreach (Match match in matches)
            {
                if (match.Success)
                {
                    string symbol = match.Groups[1].Value;
                    string quantityStr = match.Groups[2].Value;

                    int quantity = string.IsNullOrEmpty(quantityStr) ? 1 : int.Parse(quantityStr);

                    var existingComponent = components.FirstOrDefault(c => c.Element.Formula == symbol);
                    if (existingComponent != null)
                    {
                        existingComponent.Quantity += quantity;

                    }
                    else
                    {
                        var elementModel = allElements.FirstOrDefault(e => e.Formula == symbol);

                        if (elementModel != null)
                        {
                            components.Add(new ElementComponent
                            {
                                Element = elementModel,
                                Quantity = quantity
                            });
                        }
                    }
                }
            }

            return components;
        }
    }
}
