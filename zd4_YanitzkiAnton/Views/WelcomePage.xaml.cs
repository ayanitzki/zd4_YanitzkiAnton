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
                await DisplayAlert("Ошибка", "Введите имя пользователя", "OK");
                return;
            }

            string lastName = fieldName.Text;

            var mainCarousel = new MainCarouselPage(lastName);

            await Navigation.PushAsync(mainCarousel);
        }
    }
}