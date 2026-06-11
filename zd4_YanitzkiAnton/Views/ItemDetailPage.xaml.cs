using System.ComponentModel;

using Xamarin.Forms;

using zd4_YanitzkiAnton.ViewModels;

namespace zd4_YanitzkiAnton.Views
{
    public partial class ItemDetailPage : ContentPage
    {
        public ItemDetailPage()
        {
            InitializeComponent();
            BindingContext = new ItemDetailViewModel();
        }
    }
}