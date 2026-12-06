using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Toolkits.Services.Calculator
{
    public class MathExpressionEvaluator
    {
        private string _text = string.Empty;
        private int _pos;
        private bool _isDegree;
        private double _lastAnswer;

        public double Evaluate(string expression, bool isDegree, double lastAnswer)
        {
            if (string.IsNullOrWhiteSpace(expression))
                return 0;

            // Chuẩn hóa ký hiệu hiển thị về dạng dễ phân tích và tự đóng ngoặc thiếu
            _text = NormalizeExpression(expression);
            _pos = 0;
            _isDegree = isDegree;
            _lastAnswer = lastAnswer;

            double result = ParseAddSub();

            SkipWhiteSpace();
            if (_pos < _text.Length)
                throw new FormatException("Cú pháp không hợp lệ");

            if (double.IsNaN(result) || double.IsInfinity(result))
                throw new ArithmeticException("Không xác định");

            return result;
        }

        private static string NormalizeExpression(string expr)
        {
            string normalized = expr
                .Replace("×", "*")
                .Replace("÷", "/")
                .Replace("−", "-")
                .Replace(" ", "");

            // Tự động đóng các dấu ngoặc mở chưa đóng (VD: "sin(30" -> "sin(30)")
            int openCount = 0;
            foreach (char c in normalized)
            {
                if (c == '(') openCount++;
                else if (c == ')') openCount--;
            }

            if (openCount > 0)
                normalized += new string(')', openCount);

            return normalized;
        }

        private void SkipWhiteSpace()
        {
            while (_pos < _text.Length && char.IsWhiteSpace(_text[_pos]))
                _pos++;
        }

        private char Peek() => _pos < _text.Length ? _text[_pos] : '\0';

        // Mức 1: Cộng / Trừ
        private double ParseAddSub()
        {
            double left = ParseMulDiv();

            while (_pos < _text.Length)
            {
                char op = Peek();
                if (op == '+')
                {
                    _pos++;
                    left += ParseMulDiv();
                }
                else if (op == '-')
                {
                    _pos++;
                    left -= ParseMulDiv();
                }
                else break;
            }

            return left;
        }

        // Mức 2: Nhân / Chia & Nhân ẩn (VD: 2π, 2(3+4), 3sin(30))
        private double ParseMulDiv()
        {
            double left = ParseUnary();

            while (_pos < _text.Length)
            {
                char op = Peek();
                if (op == '*')
                {
                    _pos++;
                    left *= ParseUnary();
                }
                else if (op == '/')
                {
                    _pos++;
                    double right = ParseUnary();
                    if (Math.Abs(right) < double.Epsilon)
                        throw new DivideByZeroException("Không thể chia cho 0");
                    left /= right;
                }
                else if (CanStartImplicitMultiplication(op))
                {
                    left *= ParseUnary();
                }
                else break;
            }

            return left;
        }

        private static bool CanStartImplicitMultiplication(char c) =>
            c == '(' || c == 'π' || c == '√' || c == '∛' || char.IsLetter(c);

        // Mức 3: Dấu âm / dương một ngôi
        private double ParseUnary()
        {
            char op = Peek();
            if (op == '+')
            {
                _pos++;
                return ParseUnary();
            }
            if (op == '-')
            {
                _pos++;
                return -ParseUnary();
            }
            return ParsePower();
        }

        // Mức 4: Lũy thừa (kết hợp phải: 2^3^2 = 2^(3^2))
        private double ParsePower()
        {
            double left = ParsePostfix();

            if (Peek() == '^')
            {
                _pos++;
                double right = ParseUnary();
                return Math.Pow(left, right);
            }

            return left;
        }

        // Mức 5: Toán tử hậu tố (! và %)
        private double ParsePostfix()
        {
            double value = ParsePrimary();

            while (_pos < _text.Length)
            {
                char op = Peek();
                if (op == '!')
                {
                    _pos++;
                    value = Factorial(value);
                }
                else if (op == '%')
                {
                    _pos++;
                    value /= 100.0;
                }
                else break;
            }

            return value;
        }

        // Mức 6: Số, Hằng số, Ngoặc và Hàm khoa học
        private double ParsePrimary()
        {
            SkipWhiteSpace();
            char c = Peek();

            // Biểu thức trong ngoặc
            if (c == '(')
            {
                _pos++;
                double val = ParseAddSub();
                if (Peek() == ')') _pos++;
                return val;
            }

            // Số thực (hỗ trợ cả dạng 6.022e+21 nếu dán vào)
            if (char.IsDigit(c) || c == '.')
                return ParseNumber();

            // Hằng số π
            if (c == 'π')
            {
                _pos++;
                return Math.PI;
            }

            // Căn bậc 2 / bậc 3
            if (c == '√')
            {
                _pos++;
                double arg = ParsePrimary();
                if (arg < 0) throw new ArithmeticException("Lỗi miền xác định");
                return Math.Sqrt(arg);
            }

            if (c == '∛')
            {
                _pos++;
                return Math.Cbrt(ParsePrimary());
            }

            // Tên hàm hoặc hằng số (sin, asin, cos, ln, log, abs, Ans, e)
            if (char.IsLetter(c))
            {
                int start = _pos;
                while (_pos < _text.Length && (char.IsLetterOrDigit(_text[_pos]) || _text[_pos] == '₁' || _text[_pos] == '₀'))
                    _pos++;

                string ident = _text[start.._pos];

                if (ident == "e") return Math.E;
                if (ident.Equals("Ans", StringComparison.OrdinalIgnoreCase)) return _lastAnswer;

                double arg = ParsePrimary();
                return EvaluateFunction(ident.ToLowerInvariant(), arg);
            }

            throw new FormatException("Biểu thức chưa hoàn chỉnh");
        }

        private double ParseNumber()
        {
            int start = _pos;
            bool hasDot = false;

            while (_pos < _text.Length)
            {
                char c = _text[_pos];
                if (char.IsDigit(c))
                {
                    _pos++;
                }
                else if (c == '.' && !hasDot)
                {
                    hasDot = true;
                    _pos++;
                }
                else if ((c == 'E' || c == 'e') && _pos + 1 < _text.Length &&
                         (char.IsDigit(_text[_pos + 1]) || _text[_pos + 1] == '+' || _text[_pos + 1] == '-'))
                {
                    // Hỗ trợ số khoa học dạng 1.5e-5, tránh nhầm với nhân hằng số e (VD: 2e)
                    int next = _pos + 1;
                    if (_text[next] == '+' || _text[next] == '-') next++;
                    if (next < _text.Length && char.IsDigit(_text[next]))
                    {
                        _pos = next;
                        while (_pos < _text.Length && char.IsDigit(_text[_pos])) _pos++;
                    }
                    else break;
                }
                else break;
            }

            string numStr = _text[start.._pos];
            if (!double.TryParse(numStr, NumberStyles.Float, CultureInfo.InvariantCulture, out double result))
                throw new FormatException("Số không hợp lệ");

            return result;
        }

        private double EvaluateFunction(string func, double arg)
        {
            return func switch
            {
                "sin" => EvaluateSin(arg),
                "cos" => EvaluateCos(arg),
                "tan" => EvaluateTan(arg),
                "asin" => EvaluateInverseTrig(Math.Asin, arg),
                "acos" => EvaluateInverseTrig(Math.Acos, arg),
                "atan" => _isDegree ? Math.Atan(arg) * 180.0 / Math.PI : Math.Atan(arg),
                "ln" => arg > 0 ? Math.Log(arg) : throw new ArithmeticException("Lỗi miền xác định"),
                "log" or "log10" or "log₁₀" => arg > 0 ? Math.Log10(arg) : throw new ArithmeticException("Lỗi miền xác định"),
                "abs" => Math.Abs(arg),
                "sqrt" => arg >= 0 ? Math.Sqrt(arg) : throw new ArithmeticException("Lỗi miền xác định"),
                "cbrt" => Math.Cbrt(arg),
                _ => throw new FormatException($"Không hỗ trợ hàm '{func}'")
            };
        }

        private double EvaluateSin(double arg)
        {
            if (!_isDegree) return Math.Sin(arg);
            double norm = ((arg % 360.0) + 360.0) % 360.0;
            if (Math.Abs(norm % 180.0) < 1e-12) return 0.0;
            return Math.Sin(arg * Math.PI / 180.0);
        }

        private double EvaluateCos(double arg)
        {
            if (!_isDegree) return Math.Cos(arg);
            double norm = ((arg % 360.0) + 360.0) % 360.0;
            if (Math.Abs(norm - 90.0) < 1e-12 || Math.Abs(norm - 270.0) < 1e-12) return 0.0;
            return Math.Cos(arg * Math.PI / 180.0);
        }

        private double EvaluateTan(double arg)
        {
            if (!_isDegree) return Math.Tan(arg);
            double norm = ((arg % 360.0) + 360.0) % 360.0;
            if (Math.Abs(norm - 90.0) < 1e-12 || Math.Abs(norm - 270.0) < 1e-12)
                throw new ArithmeticException("Không xác định");
            if (Math.Abs(norm % 180.0) < 1e-12) return 0.0;
            return Math.Tan(arg * Math.PI / 180.0);
        }

        private double EvaluateInverseTrig(Func<double, double> fn, double arg)
        {
            if (arg < -1.0 || arg > 1.0)
                throw new ArithmeticException("Lỗi miền xác định");
            double rad = fn(arg);
            return _isDegree ? rad * 180.0 / Math.PI : rad;
        }

        private static double Factorial(double value)
        {
            if (value < 0 || Math.Abs(value - Math.Round(value)) > 1e-12)
                throw new ArithmeticException("Giai thừa chỉ áp dụng cho số nguyên ≥ 0");

            int n = (int)Math.Round(value);
            if (n > 170)
                throw new OverflowException("Tràn số");

            double result = 1.0;
            for (int i = 2; i <= n; i++)
                result *= i;
            return result;
        }
    }
}
