using TrustLayer_Africa.Models;
using TrustLayer_Africa.PageModels;

namespace TrustLayer_Africa.Pages
{
    public partial class MainPage : ContentPage
    {
        public MainPage(MainPageModel model)
        {
            InitializeComponent();
            BindingContext = model;
        }
    }
}