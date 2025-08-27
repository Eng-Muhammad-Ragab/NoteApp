using NoteApp.ViewModels;

namespace NoteApp.Views;

public partial class StudentView : ContentView
{
    private readonly StudentViewModel _studentView;

    public StudentView(StudentViewModel studentView)
	{
		InitializeComponent();
      _studentView = studentView;
    }

    private void ListView_ItemSelected(object sender, SelectedItemChangedEventArgs e)
    {
        //_studentView.setData();

    }
}