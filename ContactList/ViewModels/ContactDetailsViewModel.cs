using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ContactList.Models;
using System.Xml.Linq;
using Contact = ContactList.Models.Contact;

namespace ContactList.ViewModels
{
    public partial class ContactDetailsViewModel : ObservableObject
    {
        private readonly INavigation _navigation;

        [ObservableProperty]
        private string name;

        [ObservableProperty]
        private string email;

        [ObservableProperty]
        private string phoneNumber;

        [ObservableProperty]
        private string description;

        public ContactDetailsViewModel(INavigation navigation, Contact contact)
        {
            _navigation = navigation;

            Name = contact.Name;
            Email = contact.Email;
            PhoneNumber = contact.PhoneNumber;
            Description = contact.Description;
        }

        [RelayCommand]
        private async Task GoBack()
        {
            await _navigation.PopAsync();
        }
    }
}