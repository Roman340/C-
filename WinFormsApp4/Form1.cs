using System.Data;

namespace WinFormsApp4
{
    public partial class Form1 : Form
    {
        private readonly Dictionary<string, Action> _actions;
        private readonly Dictionary<string, Action> _hangle;

        private double firstNumber = 0;
        private double lastNumber = 0;
        private double resultNUmber = 0;

        private string hangle = "";

        public Form1()
        {
            InitializeComponent();

            // Инициализируем словарь действий
            _actions = new Dictionary<string, Action>
            {
                { "c",   () => {textBox2.Text = ""; textBox3.Text = ""; hangle = ""; firstNumber = 0; lastNumber = 0; resultNUmber = 0; } },
                { "ce",  () => textBox2.Text = "" },
                { "Кор", () => NextOperation("sqrt") },
                { "x^2", () => NextOperation("^2") },
                { "1/x", () => NextOperation("1/") },
                { "=",   Result },
                { ",",   () => textBox2.Text += "," },
                { "+", () =>  NextOperation("+")},
                { "-", () =>  NextOperation("-")},
                { "/", () =>  NextOperation("/")},
                { "*", () =>  NextOperation("*")},
            };

            _hangle = new Dictionary<string, Action>
            {
                { "+", () => resultNUmber = firstNumber + lastNumber },
                { "-", () => resultNUmber = firstNumber - lastNumber },
                { "/", () => resultNUmber = firstNumber / lastNumber },
                { "*", () => resultNUmber = firstNumber * lastNumber },
                { "sqrt", () => resultNUmber = Math.Sqrt(lastNumber) },
                { "^2", () => resultNUmber = firstNumber * firstNumber },
                { "1/", () => resultNUmber = 1 / lastNumber },
            };
        }

        private void NextOperation(string nextOperator)
        {
            double.TryParse(textBox2.Text, out double currentNUmber);

            if (!string.IsNullOrEmpty(hangle)) 
            { 
                lastNumber = currentNUmber;
                _hangle[hangle]();
                firstNumber = resultNUmber;
                textBox3.Text += $"{hangle} {lastNumber}";
            }
            else
            {
                firstNumber = currentNUmber;
                textBox3.Text = $"{firstNumber} {nextOperator} ";
            }

            hangle = nextOperator;
            textBox2.Text = "";
        }

        private void HandleClick(object sender, EventArgs e)
        {
            if (sender is not RoundedButton button) return;

            string key = button.Text;

            if (_actions.TryGetValue(key, out var action))
            {
                action();
            }
            else
            {
                textBox2.Text += key;
            }
        }

        private void Result()
        {
            //if (string.IsNullOrWhiteSpace(textBox2.Text)) return;

            double.TryParse(textBox2.Text, out lastNumber);

            if (_hangle.TryGetValue(hangle, out var calculateAction))
            {
                calculateAction();

                textBox3.Text = $"{firstNumber} {hangle} {lastNumber}";
                textBox2.Text = resultNUmber.ToString();
            }
        }
    }
}