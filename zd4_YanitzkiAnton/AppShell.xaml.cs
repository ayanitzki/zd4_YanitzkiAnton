using System;
using System.Collections.Generic;

using Xamarin.Forms;

using zd4_YanitzkiAnton.ViewModels;
using zd4_YanitzkiAnton.Views;

namespace zd4_YanitzkiAnton
{
    public partial class AppShell : Xamarin.Forms.Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute(nameof(ItemDetailPage), typeof(ItemDetailPage));
            Routing.RegisterRoute(nameof(NewItemPage), typeof(NewItemPage));
        }

    }
}
