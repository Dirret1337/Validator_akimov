using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using Validator_akimov;

namespace Validator_akimov
{
    public partial class Form1 : Form
    {
        // by ryzenvpn/akimov: инициализирует компоненты главной формы.
        public Form1()
        {
            InitializeComponent();
        }

        // by ryzenvpn/akimov: обработчик загрузки формы, сейчас дополнительная логика не требуется.
        private void Form1_Load(object sender, EventArgs e)
        {

        }

        // by ryzenvpn/akimov: получает ФИО из API и показывает ошибку, если данные не пришли.
        private void buttonGet_Click(object sender, EventArgs e)
        {

            labelFIO.Text = GetFromAPI.APIResult();
            if (labelFIO.Text == "Error")
            {
                Results.IsCorrect = false;
                labelResult.ForeColor = System.Drawing.Color.Red;
                labelResult.Text = "Данные не получены";
            }
        }

        // by ryzenvpn/akimov: проверяет полученное ФИО и записывает результат проверки в Word-документ.
        private void buttonWrite_Click(object sender, EventArgs e)
        {
            if (labelFIO.Text == null || labelFIO.Text.Length == 0 || labelFIO.Text == "" || labelFIO.Text == " ")
            {
                MessageBox.Show("Сначала необходимо получить данные");
            }
            else if (Regex.IsMatch(labelFIO.Text, @"^[А-Яа-я\s]+$"))
            {
                labelResult.ForeColor = System.Drawing.Color.Green;
                labelResult.Text = "ФИО корректно";
                Results.IsCorrect = true;
                ResultToWord.SaveResults();
            }
            else if (labelFIO.Text == "Error")
            {
                Results.IsCorrect = false;
                ResultToWord.SaveResults();
            }
            else
            {
                labelResult.ForeColor = System.Drawing.Color.Red;
                labelResult.Text = "ФИО содержит запрещённые символы";
                Results.IsCorrect = false;
                ResultToWord.SaveResults();
            }
        }
    }
}
