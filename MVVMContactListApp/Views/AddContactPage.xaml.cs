using MVVMContactListApp.Views;
using MVVMContactListApp.ViewModels;

namespace MVVMContactListApp.Views;

public partial class AddContactPage : ContentPage
{
    private readonly ContactViewModel _viewModel;

    public AddContactPage(ContactViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = viewModel;
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        _viewModel.SaveContact();
        await Navigation.PushAsync(new ContactsPage(_viewModel));
    }
}