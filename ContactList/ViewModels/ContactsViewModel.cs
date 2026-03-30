using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ContactList.Data;
using ContactList.Views;
using System.Collections.ObjectModel;
using Contact = ContactList.Models.Contact;

namespace ContactList.ViewModels
{
    public partial class ContactsViewModel : ObservableObject
    {
        private readonly INavigation _navigation;

        public ObservableCollection<Contact> Contacts => ContactStore.Contacts;

        [ObservableProperty]
        private Contact selectedContact;

        public ContactsViewModel(INavigation navigation)
        {
            _navigation = navigation;
        }

        [RelayCommand]
        private async Task ContactSelected(Contact contact)
        {
            if (contact == null)
                return;

            await _navigation.PushAsync(new ContactDetailsPage(contact));

            SelectedContact = null;
        }

        [RelayCommand]
        private async Task GoToAddContact()
        {
            await _navigation.PopAsync();
        }
    }
}