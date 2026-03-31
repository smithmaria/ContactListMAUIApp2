using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using ContactModel = MVVMContactListApp.Models.Contact;

namespace MVVMContactListApp.ViewModels;

public partial class ContactViewModel : ObservableObject
{
    public ObservableCollection<ContactModel> Contacts { get; } = new();

    [ObservableProperty] private string name = string.Empty;
    [ObservableProperty] private string email = string.Empty;
    [ObservableProperty] private string phoneNumber = string.Empty;
    [ObservableProperty] private string description = string.Empty;
    [ObservableProperty] private ContactModel? selectedContact;

    public void SaveContact()
    {
        if (string.IsNullOrWhiteSpace(Name)) return;

        Contacts.Add(new ContactModel
        {
            Name = Name,
            Email = Email,
            PhoneNumber = PhoneNumber,
            Description = Description
        });

        Name = string.Empty;
        Email = string.Empty;
        PhoneNumber = string.Empty;
        Description = string.Empty;
    }
}