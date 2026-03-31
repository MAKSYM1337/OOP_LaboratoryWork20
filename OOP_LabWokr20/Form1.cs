using System;
using System.Globalization;
using System.Windows.Forms;

namespace LabWork20
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            try
            {
                double a = ParseSide(txtA.Text, "a");
                double b = ParseSide(txtB.Text, "b");
                double c = ParseSide(txtC.Text, "c");

                double perimeter = CalculateTrianglePerimeter(a, b, c);

                lblResult.Text = "Периметр: " + perimeter;
            }
            catch (FormatException ex)
            {
                MessageBox.Show(ex.Message, "Помилка введення",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Помилка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Невідома помилка: " + ex.Message,
                    "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtA.Clear();
            txtB.Clear();
            txtC.Clear();
            lblResult.Text = "Периметр:";
        }

        private double ParseSide(string input, string name)
        {
            input = input.Trim().Replace(',', '.');

            if (string.IsNullOrWhiteSpace(input))
                throw new FormatException($"Поле для сторони {name} порожнє.");

            if (!double.TryParse(input, NumberStyles.Any,
                CultureInfo.InvariantCulture, out double value))
                throw new FormatException($"Сторона {name} повинна бути числом.");

            if (value <= 0)
                throw new ArgumentException($"Сторона {name} повинна бути більшою за 0.");

            return value;
        }

        private double CalculateTrianglePerimeter(double a, double b, double c)
        {
            if (a + b <= c || a + c <= b || b + c <= a)
                throw new ArgumentException("Трикутник з такими сторонами не існує.");

            return a + b + c;
        }
    }
}