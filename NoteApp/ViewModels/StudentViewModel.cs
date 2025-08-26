using NoteApp.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace NoteApp.ViewModels
{
    
    public class StudentViewModel : INotifyPropertyChanged

    {
        private int _age;
        private string _name;
        private string _level;
        private Students _selectedStudent;
        public int Age {
            get => _age;
            set {
                if (_age != value)
                {
                    _age = value;
                    OnPropertyChange();
                }
            } 
        }
        public string Name
        {
            get => _name;
            set
            {
                if (_name != value)
                {
                    _name = value;
                    OnPropertyChange();
                }
            }
        }
        public string Level
        {
            get => _level;
            set
            {
                if (_level != value)
                {
                    _level = value;
                    OnPropertyChange();
                }
            }
        }
        public Students SelectedStudent 
        { get => _selectedStudent;
                set
            {
                if(_selectedStudent!= value)
                {
                    _selectedStudent = value;
                    Name = _selectedStudent.Name;
                    Level = _selectedStudent.Level;
                    Age = _selectedStudent.Age;
                }
            }
                
        }

        public ObservableCollection<Students> Students { get; set; }
        public ICommand AddStudentCommand { get;}
        public ICommand DeleteStudentCommand { get;}
        public ICommand UpdateStudentCommand { get;}

        public StudentViewModel()
        {
            AddStudentCommand = new Command(AddStudent);
            DeleteStudentCommand = new Command(DeleteStudent);
            UpdateStudentCommand = new Command(UpdateStudent);
            Students = new ObservableCollection<Students>();
        }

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

        private void DeleteStudent(object obj)
        {
            Students.Remove(SelectedStudent);
        }

        private void AddStudent()
        {
            var student = new Students();
            student.Name = Name;
            student.Level = Level;
            student.Age = Age;
            if (student.Age>20 && student.Level!=""&&student.Name!="")
            {
                Students.Add(student);
                Name = string.Empty;
                Level = string.Empty;
                Age = 0;
            }

        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChange([CallerMemberName]string PropertyName=null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(PropertyName));

        }
    }
}
