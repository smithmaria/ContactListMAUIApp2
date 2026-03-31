using MVVMContactListApp.ViewModels;

namespace MVVMContactListApp.Views;

public partial class ContactsPage : ContentPage
{
    private readonly ContactViewModel _viewModel;

    public ContactsPage(ContactViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = viewModel;
    }

    private async void OnContactSelected(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is MVVMContactListApp.Models.Contact contact)
        {
            _viewModel.SelectedContact = contact;
            await Navigation.PushAsync(new ContactDetailPage(_viewModel));
        }
    }

    private async void OnAddNewClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new AddContactPage(_viewModel));
    }
}