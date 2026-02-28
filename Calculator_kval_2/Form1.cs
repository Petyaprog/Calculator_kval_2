using System;
using System.Windows.Forms;

namespace Calculator_kval_2
{
    public partial class Form1 : Form
    {
        private double firstNumber;
        private string operation;
        private bool isNewNumber;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            txtResult.Text = "0";
        }
        private void ButtonNumber_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            if (isNewNumber)
            {
                txtResult.Text = button.Text;
                isNewNumber = false;
            }
            else
            {
                txtResult.Text += button.Text;
            }
        }
        private void btnPoint_Click(object sender, EventArgs e)
        {
            if (!txtResult.Text.Contains(","))
            {
                txtResult.Text += ",";
                isNewNumber = false;
            }
        }
        private void btnSubtract_Click(object sender, EventArgs e)
        {
            try
            {
                firstNumber = Convert.ToDouble(txtResult.Text);
                operation = "-";
                isNewNumber = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка ввода числа!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                firstNumber = Convert.ToDouble(txtResult.Text);
                operation = "+";
                isNewNumber = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка ввода числа!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnMultiply_Click(object sender, EventArgs e)
        {
            try
            {
                firstNumber = Convert.ToDouble(txtResult.Text);
                operation = "*";
                isNewNumber = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка ввода числа!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnDivide_Click(object sender, EventArgs e)
        {
            try
            {
                firstNumber = Convert.ToDouble(txtResult.Text);
                operation = "/";
                isNewNumber = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка ввода числа!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnSqrt_Click(object sender, EventArgs e)
        {
            try
            {
                double number = Convert.ToDouble(txtResult.Text);

                if (firstNumber == 0)
                {
                    MessageBox.Show("Нельзя извлечь корень из отрицательного числа!",
                        "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                double result = Math.Sqrt(number);
                txtResult.Text = result.ToString();
                isNewNumber = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка ввода числа!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnPower_Click(object sender, EventArgs e)
        {
            try
            {
                firstNumber = Convert.ToDouble(txtResult.Text);
                operation = "^";
                isNewNumber = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка ввода числа!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnEquals_Click(object sender, EventArgs e)
        {
            try
            {
                double secondNumber = Convert.ToDouble(txtResult.Text);
                double result = 0;
                switch (operation)
                {
                    case "+":
                        result = firstNumber + secondNumber;
                        break;
                    case "-":
                        result = firstNumber - secondNumber;
                        break;
                    case "*":
                        result = firstNumber * secondNumber;
                        break;
                    case "/":
                        if (secondNumber == 0)
                        {
                            MessageBox.Show("Деление на ноль невозможно!",
                                "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                        result = firstNumber / secondNumber;
                        break;
                    case "^":
                        result = Math.Pow(firstNumber, secondNumber);
                        break;  
                    default:
                        return;
                }
                txtResult.Text = result.ToString();
                isNewNumber = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка ввода числа!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnClear_Click(object sender, EventArgs e)
        {
            txtResult.Text = "0";
            firstNumber = 0;
            operation = "";
            isNewNumber = true;
        }
    }
}
