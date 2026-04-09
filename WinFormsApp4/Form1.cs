using System.Data;

namespace WinFormsApp4
{
    public partial class Form1 : Form
    {
        private readonly Dictionary<string, Action> _actions;

        public Form1()
        {
            InitializeComponent();

            // Инициализируем словарь действий
            _actions = new Dictionary<string, Action>
            {
                { "<-",  () => { if (textBox1.Text.Length > 0) textBox1.Text = textBox1.Text[..^1]; } },
                { "c",   () => textBox1.Text = "" },
                { "ce",  () => textBox1.Text = "" },
                { "Кор", () => textBox1.Text += "sqrt(" }, // DataTable понимает sqrt(x)
                { "x^2", () => textBox1.Text += "^2" },
                { "1/x", () => textBox1.Text += "1/" },
                { "=",   Result },
                { ",",   () => textBox1.Text += "," } // DataTable требует точку вместо запятой
            };
        }

        private void HandleClick(object sender, EventArgs e)
        {
            if (sender is not Button button) return;

            string key = button.Text;

            if (_actions.TryGetValue(key, out var action))
            {
                action();
            }
            else
            {
                // Для всех остальных кнопок (цифры, +, -, *, /) просто добавляем текст
                textBox1.Text += key;
            }
        }

        private void Result()
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text)) return;

            try
            {
                // Используем InvariantCulture, чтобы точка всегда была разделителем
                string expr = textBox1.Text.Replace(",", ".");

                // 1. Обработка КОРНЯ: sqrt(число)
                // Находит sqrt(9), sqrt(144) и т.д.
                var sqrtMatch = System.Text.RegularExpressions.Regex.Match(expr, @"sqrt\(([^)]+)\)");
                while (sqrtMatch.Success)
                {
                    if (double.TryParse(sqrtMatch.Groups[1].Value, System.Globalization.CultureInfo.InvariantCulture, out double val))
                    {
                        string res = Math.Sqrt(val).ToString(System.Globalization.CultureInfo.InvariantCulture);
                        expr = expr.Replace(sqrtMatch.Value, res);
                    }
                    sqrtMatch = System.Text.RegularExpressions.Regex.Match(expr, @"sqrt\(([^)]+)\)");
                }

                // 2. Обработка СТЕПЕНИ: число^число
                // Находит 2^3, 5^2 и т.д.
                var powMatch = System.Text.RegularExpressions.Regex.Match(expr, @"(\d+(\.\d+)?)\^(\d+(\.\d+)?)");
                while (powMatch.Success)
                {
                    double baseNum = double.Parse(powMatch.Groups[1].Value, System.Globalization.CultureInfo.InvariantCulture);
                    double expNum = double.Parse(powMatch.Groups[3].Value, System.Globalization.CultureInfo.InvariantCulture);

                    string res = Math.Pow(baseNum, expNum).ToString(System.Globalization.CultureInfo.InvariantCulture);
                    expr = expr.Replace(powMatch.Value, res);

                    powMatch = System.Text.RegularExpressions.Regex.Match(expr, @"(\d+(\.\d+)?)\^(\d+(\.\d+)?)");
                }

                // 3. Финальный расчет базовой арифметики (+ - * /)
                var finalResult = new DataTable().Compute(expr, null);
                textBox1.Text = finalResult.ToString();
            }
            catch (Exception)
            {
                textBox1.Text = "Ошибка";
            }
        }


    }
}