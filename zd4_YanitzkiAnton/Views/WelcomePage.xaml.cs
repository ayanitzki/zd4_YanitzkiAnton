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
    public partial class WelcomePage : ContentPage
    {
        public WelcomePage()
        {
            InitializeComponent();
        }

        private async void SignIn_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(fieldName.Text))
            {
                await DisplayAlert("Ошибка", "Введите вашу фамилию в поле Имя пользователя", "OK");
                return;
            }

            string lastName = fieldName.Text;

            var mainTabs = new TabbedPage
            {
                BarBackgroundColor = Color.White,
                BarTextColor = Color.Black
            };

            mainTabs.Children.Add(new CreditCalculatorPage(lastName) { Title = "Кредитный калькулятор" });
            mainTabs.Children.Add(new CurrencyRatesPage { Title = "Курсы валют" });

            await Navigation.PushAsync(mainTabs);
        }
    }
}