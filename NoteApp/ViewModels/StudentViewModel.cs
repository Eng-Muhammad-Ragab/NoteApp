using NoteApp.Models;
using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace NoteApp.ViewModels
{
    
    public class StudentViewModel : ObserverableObject

    {
        [ObservableProperty]
        private int _age;

        [ObservableProperty]
        private string _name;

        [ObservableProperty]
        private string _level;

        [ObservableProperty]
        private Students _selectedStudent;
        public ObservableCollection<Students> Students { get; set; }

        public StudentViewModel()
        {
            Students = new ObservableCollection<Students>();
        }
        [RelayCommand]
        private void UpdateStudent()
        {
            foreach (var student in Students.ToList())
            {
                if(SelectedStudent==student)
                {
                    var NewStudent = new Students()
                    {
                        Age = Age,
                        Name = Name,
                        Level = Level,

                    };
                    Students.Remove(student);
                    Students.Add(NewStudent);

                }
            }
           
        }
        [RelayCommand]
        private void DeleteStudent(object obj)
        {
            Students.Remove(SelectedStudent);
        }
        [RelayCommand]
        private void AddStudent()
        {
            var student = new Students();
            student.Name = Name;
            student.Level = Level;
            student.Age = Age;
            if (student.Age > 20 && student.Level != "" && student.Name != "")
            {
                Students.Add(student);
                Name = string.Empty;
                Level = string.Empty;
                Age = 0;
            }

        }
    }
}
