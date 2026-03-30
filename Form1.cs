using System;
using System.Windows.Forms;

namespace CarCost
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void buttonCalc_Click(object sender, EventArgs e)
        {
            // Базова ціна
            if (!double.TryParse(textBase.Text, out double basePrice))
            {
                MessageBox.Show("Введіть правильну базову ціну!");
                return;
            }

            double finalPrice = basePrice;

            // Додаткові опції
            if (checkABS.Checked) finalPrice += 5000;
            if (checkAirbag.Checked) finalPrice += 8000;
            if (checkClimate.Checked) finalPrice += 15000;
            if (checkMultimedia.Checked) finalPrice += 10000;

            // Виведення
            textResult.Text =
                $"Базова ціна: {basePrice} грн\n" +
                $"-------------------------\n" +
                $"Додаткові опції:\n" +
                $"{(checkABS.Checked ? "ABS +5000\n" : "")}" +
                $"{(checkAirbag.Checked ? "Подушки безпеки +8000\n" : "")}" +
                $"{(checkClimate.Checked ? "Клімат-контроль +15000\n" : "")}" +
                $"{(checkMultimedia.Checked ? "Мультимедіа +10000\n" : "")}" +
                $"-------------------------\n" +
                $"Кінцева вартість: {finalPrice} грн";
        }
    }
}
