using ContactList.ViewModels;

namespace ContactList.Views
{
    public partial class ContactsPage : ContentPage
    {
        public ContactsPage()
        {
            InitializeComponent();
            BindingContext = new ContactsViewModel(Navigation);
        }
    }
}