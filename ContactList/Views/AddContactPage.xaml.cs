using ContactList.ViewModels;

namespace ContactList.Views
{
    public partial class AddContactPage : ContentPage
    {
        public AddContactPage()
        {
            InitializeComponent();
            BindingContext = new AddContactViewModel(Navigation);
        }
    }
}