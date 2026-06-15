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
    public partial class CreditResultPage : ContentPage
    {
        public CreditResultPage()
        {
            InitializeComponent();
        }

        public CreditResultPage(string monthly, string total, string overpayment)
        {
            InitializeComponent();

            MonthlyPaymentLabel.Text = monthly;
            TotalPaymentLabel.Text = total;
            OverpaymentLabel.Text = overpayment;
        }

        private async void OnBack_Clicked(object sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }
    }
}