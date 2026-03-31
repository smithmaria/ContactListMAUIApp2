using MVVMContactListApp.ViewModels;

namespace MVVMContactListApp.Views;

public partial class ContactDetailPage : ContentPage
{
    public ContactDetailPage(ContactViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    private async void OnBackClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}