using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace zd4_YanitzkiAnton.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class CreditCalculatorPage : ContentPage
    {
        public CreditCalculatorPage(string lastname)
        {
            InitializeComponent();

            Title = $"Привет, {lastname}";
        }
        public CreditCalculatorPage()
        {
            InitializeComponent();

        }
        private void OnSliderValueChanged(object sender, ValueChangedEventArgs e)
        {
            CalculateLoan();
        }

        //Вызывается при изменении текста в Entry или выборе в Picker
        private void OnInputChanged(object sender, EventArgs e)
        {
            CalculateLoan();
        }
        private void CalculateLoan()
        {
            //Проверяем, что все поля заполнены корректно
            if (string.IsNullOrWhiteSpace(AmountEntry?.Text) ||
                string.IsNullOrWhiteSpace(MonthsEntry?.Text) ||
                PaymentTypePicker?.SelectedIndex == -1)
            {
                ClearResults();
                return;
            }

            //Пробуем считать числа из полей
            if (!double.TryParse(AmountEntry.Text, out double creditAmount) ||
                !int.TryParse(MonthsEntry.Text, out int monthsCount) ||
                monthsCount <= 0 || creditAmount <= 0)
            {
                ClearResults();
                return;
            }

            //Округляем ставку до целых (как в вашем StringFormat='{0:F0}%')
            double annualRate = Math.Round(RateSlider.Value);
            double monthlyRate = (annualRate / 100) / 12;

            double monthlyPayment = 0;
            double totalPayment = 0;

            //Если ставка 0%, то расчет идет простым делением
            if (annualRate == 0)
            {
                monthlyPayment = creditAmount / monthsCount;
                totalPayment = creditAmount;
            }
            else if (PaymentTypePicker.SelectedIndex == 0)
            {
                //1. АННУИТЕТНЫЙ ПЛАТЕЖ (одинаковый каждый месяц)
                monthlyPayment = creditAmount * (monthlyRate * Math.Pow(1 + monthlyRate, monthsCount)) /
                                 (Math.Pow(1 + monthlyRate, monthsCount) - 1);
                totalPayment = monthlyPayment * monthsCount;
            }
            else
            {
                //2. ДИФФЕРЕНЦИРОВАННЫЙ ПЛАТЕЖ (уменьшается, выводим диапазон или первый платеж)
                //Рассчитываем первый (максимальный) и последний (минимальный) платежи
                double mainDebtPayment = creditAmount / monthsCount;
                double firstMonthPayment = mainDebtPayment + (creditAmount * monthlyRate);

                // Считаем общую сумму всех платежей по формуле арифметической прогрессии
                double lastMonthPayment = mainDebtPayment + (mainDebtPayment * monthlyRate);
                totalPayment = ((firstMonthPayment + lastMonthPayment) * monthsCount) / 2;

            }

            // Выводим результаты для Аннуитетного или 0% платежа
            MonthlyPaymentLabel.Text = $"{monthlyPayment:F2} руб.";
            TotalPaymentLabel.Text = $"{totalPayment:F2} руб.";
            OverpaymentLabel.Text = $"{(totalPayment - creditAmount):F2} руб.";
        }

        //Сброс текста результатов, если данные стерты
        private void ClearResults()
        {
            if (MonthlyPaymentLabel != null) MonthlyPaymentLabel.Text = "....";
            if (TotalPaymentLabel != null) TotalPaymentLabel.Text = "....";
            if (OverpaymentLabel != null) OverpaymentLabel.Text = "....";
        }
    }
}