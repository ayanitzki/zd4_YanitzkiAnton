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
    public partial class CurrencyRatesPage : ContentPage
    {
        public CurrencyRatesPage()
        {
            InitializeComponent();
            DateTime date = DateTime.Today;
        }
    }
}