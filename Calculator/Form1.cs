using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Calculator
{
    public partial class Form1 : Form
    {
        private void Form1_Load(object sender, EventArgs e)
        {

        }
        private double result = 0;          // текущее значение
        private string operation = "";      // текущая операция
        private bool isOperationPressed = false;

        public Form1()
        {
            InitializeComponent();
        }

        // обработка нажатия цифр
        private void Button_Click(object sender, EventArgs e)
        {
            if (textBox_Result.Text == "0" || isOperationPressed)
                textBox_Result.Clear();

            isOperationPressed = false;
            Button button = (Button)sender;
            textBox_Result.Text += button.Text;
        }

        // обработка операторов
        private void Operator_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;

            if (result != 0)
            {
                buttonEquals.PerformClick();   // сразу считаем предыдущее выражение
                operation = button.Text;
                isOperationPressed = true;
            }
            else
            {
                result = double.Parse(textBox_Result.Text);
                operation = button.Text;
                isOperationPressed = true;
            }
        }

        // очистка
        private void ButtonC_Click(object sender, EventArgs e)
        {
            textBox_Result.Text = "0";
            result = 0;
            operation = "";
        }

        // равно
        private void ButtonEquals_Click(object sender, EventArgs e)
        {
            double num2 = double.Parse(textBox_Result.Text);

            switch (operation)
            {
                case "+": result += num2; break;
                case "-": result -= num2; break;
                case "*": result *= num2; break;
                case "/":
                    if (num2 != 0) result /= num2;
                    else MessageBox.Show("Деление на ноль запрещено!");
                    break;
            }

            textBox_Result.Text = result.ToString();
            operation = "";
        }

        private void TextBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
