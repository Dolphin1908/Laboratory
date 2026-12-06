using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows;
using Toolkits.Services.Calculator;

namespace Toolkits.Features.Calculator
{
    public partial class CalculatorViewModel : ObservableObject, IParameterReceiver
    {
        private readonly MathExpressionEvaluator _evaluator = new();

        private double _lastAnswerValue;
        private double _memoryValue;
        private bool _justEvaluated;
        private bool _hasError;

        private static readonly string[] MultiCharTokens =
        {
            "asin(", "acos(", "atan(", "log₁₀(", "sin(", "cos(", "tan(",
            "abs(", "×10^", "Ans", "ln(", "√(", "∛("
        };

        // =========================================================
        // 1. TRẠNG THÁI HIỂN THỊ & CHẾ ĐỘ
        // =========================================================
        [ObservableProperty]
        private string _displayValue = "0";

        [ObservableProperty]
        private string _expressionText = string.Empty;

        [ObservableProperty]
        private string _lastAnswer = "0";

        [ObservableProperty]
        private string _scientificNotation = "0 × 10⁰";

        [ObservableProperty]
        private bool _isScientificMode;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(IsRadianMode))]
        private bool _isDegreeMode = true;

        public bool IsRadianMode
        {
            get => !_isDegreeMode;
            set
            {
                if (IsDegreeMode == value)
                    IsDegreeMode = !value;
            }
        }

        [ObservableProperty]
        private bool _isSecondFunction;

        [ObservableProperty]
        private bool _hasMemory;

        // Nhận tham số khi mở từ WindowManager (VD: "Scientific" hoặc biểu thức tính nhanh)
        public void ReceiveParameter(object parameter)
        {
            if (parameter is not string param || string.IsNullOrWhiteSpace(param))
                return;

            if (param.Equals("Scientific", StringComparison.OrdinalIgnoreCase))
            {
                IsScientificMode = true;
            }
            else if (param.Equals("Basic", StringComparison.OrdinalIgnoreCase))
            {
                IsScientificMode = false;
            }
            else
            {
                // Mở sẵn với biểu thức gửi từ widget Máy tính nhanh ở Dashboard
                DisplayValue = param;
                _justEvaluated = false;
                _hasError = false;
                Evaluate();
            }
        }

        // =========================================================
        // 2. NHẬP SỐ, TOÁN TỬ & HÀM KHOA HỌC
        // =========================================================
        [RelayCommand]
        private void InputToken(string token)
        {
            if (string.IsNullOrEmpty(token)) return;

            token = token switch
            {
                "*" => "x",
                "/" => "÷",
                "," => ".",
                _   => token
            };

            if (_hasError)
                ClearAll();

            bool isBinaryOperator = token is "+" or "-" or "×" or "÷" or "^" or "%" or "!" or "×10^";

            if (_justEvaluated)
            {
                if (isBinaryOperator)
                {
                    // Nối tiếp phép tính ngay trên kết quả vừa tính
                    _justEvaluated = false;
                }
                else
                {
                    // Nhập số/hằng số mới -> Bắt đầu phép tính mới
                    DisplayValue = token == "." ? "0." : token;
                    ExpressionText = string.Empty;
                    _justEvaluated = false;
                    UpdateScientificPreview();
                    return;
                }
            }

            if (DisplayValue == "0")
            {
                if (token == ".")
                {
                    DisplayValue = "0.";
                }
                else if (isBinaryOperator)
                {
                    DisplayValue = "0" + token;
                }
                else
                {
                    DisplayValue = token;
                }
            }
            else
            {
                // Chặn nhập 2 dấu thập phân trong cùng một số
                if (token == "." && CurrentNumberAlreadyHasDot())
                    return;

                // Tránh nối 2 toán tử cơ bản liên tiếp (+, -, ×, ÷, ^) -> thay thế toán tử cũ
                if (token is "+" or "-" or "×" or "÷" or "^" &&
                    DisplayValue.Length > 0 &&
                    "+-×÷^".Contains(DisplayValue[^1]))
                {
                    DisplayValue = DisplayValue[..^1] + token;
                }
                else
                {
                    DisplayValue += token;
                }
            }

            UpdateScientificPreview();
        }

        [RelayCommand]
        private void InputFunction(string funcName)
        {
            if (string.IsNullOrEmpty(funcName)) return;

            if (_hasError)
                ClearAll();

            // Tự động đổi sang hàm lượng giác ngược khi nút 2nd đang bật
            string actualFunc = funcName switch
            {
                "sin" when IsSecondFunction => "asin(",
                "cos" when IsSecondFunction => "acos(",
                "tan" when IsSecondFunction => "atan(",
                "sin" => "sin(",
                "cos" => "cos(",
                "tan" => "tan(",
                "ln" => "ln(",
                "log10" => "log₁₀(",
                "sqrt" => "√(",
                "cbrt" => "∛(",
                "abs" => "abs(",
                _ => funcName + "("
            };

            if (_justEvaluated)
            {
                // Nếu vừa bấm '=', bọc kết quả vừa tính vào hàm (VD: 30 -> sin(30))
                DisplayValue = $"{actualFunc}{DisplayValue})";
                _justEvaluated = false;
                UpdateScientificPreview();
                return;
            }

            DisplayValue = DisplayValue == "0"
                ? actualFunc
                : DisplayValue + actualFunc;

            UpdateScientificPreview();
        }

        // Xử lý nhanh: x², x³, 1/x
        [RelayCommand]
        private void ApplyPowerOrReciprocal(string op)
        {
            if (_hasError) ClearAll();

            switch (op)
            {
                case "square":
                    InputToken("^2");
                    break;
                case "cube":
                    InputToken("^3");
                    break;
                case "reciprocal":
                    if (_justEvaluated || IsSimpleNumber(DisplayValue))
                    {
                        DisplayValue = $"1/({DisplayValue})";
                        _justEvaluated = false;
                    }
                    else
                    {
                        DisplayValue = DisplayValue == "0" ? "1/(" : DisplayValue + "1/(";
                    }
                    UpdateScientificPreview();
                    break;
            }
        }

        [RelayCommand]
        private void ProcessKeyboardText (string text)
        {
            if (string.IsNullOrEmpty(text)) return;

            foreach (char c in text)
            {
                switch (c)
                {
                    case >= '0' and <= '9':
                    case '+':
                    case '-':
                    case '(':
                    case ')':
                    case '^':
                    case '%':
                    case '!':
                        InputToken(c.ToString());
                        break;

                    case '.' or ',':
                        InputToken(".");
                        break;

                    case '*' or 'x' or 'X':
                        InputToken("×");
                        break;

                    case '/':
                        InputToken("÷");
                        break;

                    case '=':
                        Evaluate();
                        break;

                    // Phím tắt nhanh cho hằng số ở Scientific Mode
                    case 'p' or 'P':
                        InputToken("π");
                        break;

                    case 'e' or 'E':
                        InputToken("e");
                        break;
                }
            }
        }

        // Nút đổi dấu (±)
        [RelayCommand]
        private void Negate()
        {
            if (_hasError || DisplayValue == "0") return;

            if (IsSimpleNumber(DisplayValue))
            {
                DisplayValue = DisplayValue.StartsWith('-')
                    ? DisplayValue[1..]
                    : "-" + DisplayValue;
                UpdateScientificPreview();
                return;
            }

            // Nếu cuối biểu thức là (-số) thì mở ngoặc lại, ngược lại bọc số cuối thành (-số)
            var wrappedMatch = Regex.Match(DisplayValue, @"\(-(\d+(?:\.\d+)?)\)$");
            if (wrappedMatch.Success)
            {
                DisplayValue = DisplayValue[..wrappedMatch.Index] + wrappedMatch.Groups[1].Value;
            }
            else
            {
                var numMatch = Regex.Match(DisplayValue, @"(\d+(?:\.\d+)?)$");
                if (numMatch.Success)
                {
                    DisplayValue = DisplayValue[..numMatch.Index] + $"(-{numMatch.Groups[1].Value})";
                }
                else
                {
                    DisplayValue = $"(-({DisplayValue}))";
                }
            }

            _justEvaluated = false;
            UpdateScientificPreview();
        }

        // =========================================================
        // 3. TÍNH TOÁN (=), XÓA TẤT CẢ (AC), XÓA LÙI (BACKSPACE)
        // =========================================================
        [RelayCommand]
        private void Evaluate()
        {
            if (_hasError || string.IsNullOrWhiteSpace(DisplayValue))
                return;

            try
            {
                string rawExpression = DisplayValue;
                double result = _evaluator.Evaluate(rawExpression, IsDegreeMode, _lastAnswerValue);

                // Khử sai số dấu phẩy động kiểu 0.1 + 0.2 = 0.30000000000000004
                result = CleanPrecision(result);

                ExpressionText = $"{rawExpression} =";
                _lastAnswerValue = result;
                LastAnswer = FormatCompactAnswer(result);
                DisplayValue = FormatDisplayNumber(result);
                ScientificNotation = FormatScientificNotation(result);
                _justEvaluated = true;
            }
            catch (Exception ex)
            {
                ExpressionText = DisplayValue;
                DisplayValue = ex.Message;
                ScientificNotation = "—";
                _hasError = true;
                _justEvaluated = true;
            }
        }

        [RelayCommand]
        private void ClearAll()
        {
            DisplayValue = "0";
            ExpressionText = string.Empty;
            ScientificNotation = "0 × 10⁰";
            _justEvaluated = false;
            _hasError = false;
        }

        [RelayCommand]
        private void Backspace()
        {
            if (_hasError || _justEvaluated)
            {
                ClearAll();
                return;
            }

            if (DisplayValue.Length <= 1)
            {
                DisplayValue = "0";
                ScientificNotation = "0 × 10⁰";
                return;
            }

            // Xóa trọn vẹn các token nhiều ký tự (VD: sin(, asin(, Ans, ×10^)
            foreach (string token in MultiCharTokens)
            {
                if (DisplayValue.EndsWith(token, StringComparison.Ordinal))
                {
                    DisplayValue = DisplayValue[..^token.Length];
                    if (string.IsNullOrEmpty(DisplayValue)) DisplayValue = "0";
                    UpdateScientificPreview();
                    return;
                }
            }

            DisplayValue = DisplayValue[..^1];
            if (string.IsNullOrEmpty(DisplayValue) || DisplayValue == "-")
                DisplayValue = "0";

            UpdateScientificPreview();
        }

        // =========================================================
        // 4. BỘ NHỚ (MC, MR, M+, M-, MS) & COPY CLIPBOARD
        // =========================================================
        [RelayCommand]
        private void MemoryClear()
        {
            _memoryValue = 0;
            HasMemory = false;
        }

        [RelayCommand]
        private void MemoryRecall()
        {
            if (!HasMemory) return;

            string memText = FormatDisplayNumber(_memoryValue);
            if (_hasError || _justEvaluated || DisplayValue == "0")
            {
                DisplayValue = memText;
                _hasError = false;
                _justEvaluated = false;
            }
            else
            {
                DisplayValue += memText;
            }

            UpdateScientificPreview();
        }

        [RelayCommand]
        private void MemoryAdd()
        {
            if (TryGetCurrentNumericValue(out double val))
            {
                _memoryValue = CleanPrecision(_memoryValue + val);
                HasMemory = true;
                _justEvaluated = true;
            }
        }

        [RelayCommand]
        private void MemorySubtract()
        {
            if (TryGetCurrentNumericValue(out double val))
            {
                _memoryValue = CleanPrecision(_memoryValue - val);
                HasMemory = true;
                _justEvaluated = true;
            }
        }

        [RelayCommand]
        private void MemoryStore()
        {
            if (TryGetCurrentNumericValue(out double val))
            {
                _memoryValue = val;
                HasMemory = true;
                _justEvaluated = true;
            }
        }

        [RelayCommand]
        private void CopyResult()
        {
            if (!_hasError && !string.IsNullOrWhiteSpace(DisplayValue))
            {
                Clipboard.SetText(DisplayValue);
            }
        }

        // =========================================================
        // 5. HÀM ĐỊNH DẠNG SỐ & DẠNG CHUẨN KHOA HỌC (a × 10ⁿ)
        // =========================================================
        private bool TryGetCurrentNumericValue(out double value)
        {
            value = 0;
            if (_hasError) return false;

            if (double.TryParse(DisplayValue, NumberStyles.Float, CultureInfo.InvariantCulture, out value))
                return true;

            try
            {
                value = CleanPrecision(_evaluator.Evaluate(DisplayValue, IsDegreeMode, _lastAnswerValue));
                return true;
            }
            catch
            {
                return false;
            }
        }

        private void UpdateScientificPreview()
        {
            if (double.TryParse(DisplayValue, NumberStyles.Float, CultureInfo.InvariantCulture, out double val))
            {
                ScientificNotation = FormatScientificNotation(val);
            }
        }

        private bool CurrentNumberAlreadyHasDot()
        {
            for (int i = DisplayValue.Length - 1; i >= 0; i--)
            {
                char c = DisplayValue[i];
                if (c == '.') return true;
                if (!char.IsDigit(c)) return false;
            }
            return false;
        }

        private static bool IsSimpleNumber(string text) =>
            double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out _);

        private static double CleanPrecision(double value)
        {
            if (value == 0 || double.IsNaN(value) || double.IsInfinity(value))
                return value;

            // Giữ 12 chữ số có nghĩa để loại bỏ nhiễu IEEE 754 mà vẫn bảo toàn độ chính xác STEM
            return double.Parse(value.ToString("G12", CultureInfo.InvariantCulture), CultureInfo.InvariantCulture);
        }

        private static string FormatDisplayNumber(double value)
        {
            if (value == 0) return "0";
            double abs = Math.Abs(value);

            // Nếu quá lớn (>= 10^12) hoặc quá nhỏ (< 10^-6) thì tự chuyển sang dạng e
            if (abs >= 1e12 || abs < 1e-6)
                return value.ToString("0.######e+0", CultureInfo.InvariantCulture);

            return value.ToString("0.##########", CultureInfo.InvariantCulture);
        }

        private static string FormatCompactAnswer(double value)
        {
            if (value == 0) return "0";
            double abs = Math.Abs(value);
            if (abs >= 1e7 || abs < 1e-4)
                return value.ToString("0.###e+0", CultureInfo.InvariantCulture);

            return value.ToString("0.######", CultureInfo.InvariantCulture);
        }

        public static string FormatScientificNotation(double value)
        {
            if (double.IsNaN(value) || double.IsInfinity(value))
                return "Không xác định";

            if (value == 0)
                return "0 × 10⁰";

            int exponent = (int)Math.Floor(Math.Log10(Math.Abs(value)));
            double mantissa = value / Math.Pow(10, exponent);
            double roundedMantissa = Math.Round(mantissa, 6);

            if (Math.Abs(roundedMantissa) >= 10.0)
            {
                roundedMantissa /= 10.0;
                exponent++;
            }

            string mantissaStr = roundedMantissa.ToString("0.######", CultureInfo.InvariantCulture);
            return $"{mantissaStr} × 10{ToSuperscript(exponent)}";
        }

        private static string ToSuperscript(int number)
        {
            string digits = number.ToString(CultureInfo.InvariantCulture);
            var sb = new StringBuilder(digits.Length);

            foreach (char c in digits)
            {
                sb.Append(c switch
                {
                    '-' => '⁻',
                    '0' => '⁰',
                    '1' => '¹',
                    '2' => '²',
                    '3' => '³',
                    '4' => '⁴',
                    '5' => '⁵',
                    '6' => '⁶',
                    '7' => '⁷',
                    '8' => '⁸',
                    '9' => '⁹',
                    _ => c
                });
            }

            return sb.ToString();
        }
    }
}
