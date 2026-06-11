using System;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;

using zd4_YanitzkiAnton.Services;
using zd4_YanitzkiAnton.Views;

namespace zd4_YanitzkiAnton
{
    public partial class App : Application
    {

        public App()
        {
            InitializeComponent();

            // Создаем контейнер с вкладками
            var tabbedPage = new TabbedPage
            {
                BarBackgroundColor = Color.White,
                BarTextColor = Color.Black
            };

            // Добавляем две страницы внутрь вкладок
            tabbedPage.Children.Add(new CreditCalculatorPage { Title = "Кредитный калькулятор" });
            tabbedPage.Children.Add(new CurrencyRatesPage { Title = "Курсы валют" });

            // Назначаем созданные вкладки главным экраном приложения
            MainPage = tabbedPage;
        }

        protected override void OnStart()
        {
        }

        protected override void OnSleep()
        {
        }

        protected override void OnResume()
        {
        }
    }
}
