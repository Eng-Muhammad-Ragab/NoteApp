using NoteApp.Views;
using System.ComponentModel;

namespace NoteApp
{
    public partial class MainPage : ContentPage
    {
        private readonly StudentView _studentView;

        public MainPage(StudentView studentView)
        {
            InitializeComponent( );
            
            _studentView = studentView;
            Container.Content = _studentView;
        }
    }
}
