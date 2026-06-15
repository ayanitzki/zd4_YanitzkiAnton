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
    public partial class MainCarouselPage : CarouselPage
    {
        // Конструктор по умолчанию
        public MainCarouselPage()
        {
            InitializeComponent();
            DateTime date = DateTime.Today; // Ваша изначальная строка из CurrencyRatesPage
        }

        // Главный конструктор, принимающий фамилию
        public MainCarouselPage(string lastName)
        {
            InitializeComponent();
            DateTime date = DateTime.Today; // Ваша изначальная строка из CurrencyRatesPage

            // Выводим фамилию на плашку первого слайда
            UserDisplayLabel.Text = lastName.ToUpper();
        }

        private async void OnCalculateCredit_Clicked(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(AmountEntry.Text) ||
                string.IsNullOrWhiteSpace(MonthsEntry.Text) ||
                PaymentTypePicker.SelectedIndex == -1)
            {
                await DisplayAlert("Ошибка", "Заполните все поля для расчета!", "OK");
                return;
            }

            if (!double.TryParse(AmountEntry.Text, out double creditAmount) ||
                !int.TryParse(MonthsEntry.Text, out int monthsCount) ||
                monthsCount <= 0 || creditAmount <= 0)
            {
                await DisplayAlert("Ошибка", "Введите корректные положительные числа!", "OK");
                return;
            }

            double annualRate = Math.Round(RateSlider.Value);
            double monthlyRate = (annualRate / 100) / 12;
            double monthlyPayment = 0;
            double totalPayment = 0;

            if (annualRate == 0)
            {
                monthlyPayment = creditAmount / monthsCount;
                totalPayment = creditAmount;
            }
            else if (PaymentTypePicker.SelectedIndex == 0)
            {
                // Аннуитетный платеж
                monthlyPayment = creditAmount * (monthlyRate * Math.Pow(1 + monthlyRate, monthsCount)) /
                                 (Math.Pow(1 + monthlyRate, monthsCount) - 1);
                totalPayment = monthlyPayment * monthsCount;
            }
            else
            {
                // Дифференцированный платеж
                double mainDebtPayment = creditAmount / monthsCount;
                double firstMonthPayment = mainDebtPayment + (creditAmount * monthlyRate);
                double lastMonthPayment = mainDebtPayment + (mainDebtPayment * monthlyRate);

                totalPayment = ((firstMonthPayment + lastMonthPayment) * monthsCount) / 2;
                monthlyPayment = firstMonthPayment;
            }

            string monthlyStr = $"{monthlyPayment:F2} руб.";
            string totalStr = $"{totalPayment:F2} руб.";
            string overpaymentStr = $"{(totalPayment - creditAmount):F2} руб.";

            // Переход на отдельный экран результатов
            await Navigation.PushAsync(new CreditResultPage(monthlyStr, totalStr, overpaymentStr));
        }
    }
}