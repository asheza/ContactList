using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ContactList.Data;
using ContactList.Models;
using ContactList.Views;
using ContactList.Data;
using ContactList.Views;
using System.Xml.Linq;
using Contact = ContactList.Models.Contact;

namespace ContactList.ViewModels
{
    public partial class AddContactViewModel : ObservableObject
    {
        private readonly INavigation _navigation;

        [ObservableProperty]
        private string name = string.Empty;

        [ObservableProperty]
        private string email = string.Empty;

        [ObservableProperty]
        private string phoneNumber = string.Empty;

        [ObservableProperty]
        private string description = string.Empty;

        public AddContactViewModel(INavigation navigation)
        {
            _navigation = navigation;
        }

        [RelayCommand]
        private async Task SaveContact()
        {
            if (string.IsNullOrWhiteSpace(Name) ||
                string.IsNullOrWhiteSpace(Email) ||
                string.IsNullOrWhiteSpace(PhoneNumber))
            {
                await Application.Current.MainPage.DisplayAlert(
                    "Missing Information",
                    "Please enter Name, Email, and Phone Number.",
                    "OK");
                return;
            }

            ContactStore.Contacts.Add(new Contact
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
                       
            await _navigation.PushAsync(new ContactsPage());
        }
    }
}