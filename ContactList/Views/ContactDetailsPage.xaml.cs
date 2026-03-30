using ContactList.ViewModels;
using Contact = ContactList.Models.Contact;

namespace ContactList.Views
{
    public partial class ContactDetailsPage : ContentPage
    {
        public ContactDetailsPage(Contact contact)
        {
            InitializeComponent();
            BindingContext = new ContactDetailsViewModel(Navigation, contact);
        }
    }
}