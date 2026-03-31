using MVVMContactListApp.Views;

namespace MVVMContactListApp;

public partial class App : Application
{
    public App(AddContactPage addContactPage)
    {
        InitializeComponent();
        MainPage = new NavigationPage(addContactPage);
    }
}