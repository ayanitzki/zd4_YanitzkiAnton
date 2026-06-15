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

            MainPage = new NavigationPage(new zd4_YanitzkiAnton.Views.WelcomePage());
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
