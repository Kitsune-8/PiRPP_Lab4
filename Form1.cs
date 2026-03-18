using System;
using System.Windows.Forms;

namespace Lab_4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // Задача 1: Метод приветствия
        private string SayHelloTo(string name)
        {
            return $"Hello, {name}!";
        }

        // Задача 2: Метод вычисления возраста (в сокращенной форме с =>)
        private string CalculateAge(int birthYear, int currentYear) =>
            $"Возраст: {currentYear - birthYear} лет";

        private void btnGreet_Click(object sender, EventArgs e)
        {
            string name1 = "Tom";
            string name2 = "Bob";
            string name3 = "Alice";

            // Демонстрация работы метода SayHelloTo
            lblGreet1.Text = SayHelloTo(name1);
            lblGreet2.Text = SayHelloTo(name2);
            lblGreet3.Text = SayHelloTo(name3);
        }

        private void btnCalculateAge_Click(object sender, EventArgs e)
        {
            // Вызов метода CalculateAge дважды
            lblAge1.Text = CalculateAge(1990, 2024);
            lblAge2.Text = CalculateAge(2005, 2024);
        }
    }
}