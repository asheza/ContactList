using System.Collections.ObjectModel;
using Contact = ContactList.Models.Contact;

namespace ContactList.Data
{
    public static class ContactStore
    {
        public static ObservableCollection<Contact> Contacts { get; } = new ObservableCollection<Contact>();
    }
}