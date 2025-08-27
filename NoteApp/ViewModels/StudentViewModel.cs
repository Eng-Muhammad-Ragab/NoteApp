using NoteApp.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using NoteApp.Data;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace NoteApp.ViewModels
{

    public partial class StudentViewModel : ObservableObject

    {
        [ObservableProperty]
        int age;

        [ObservableProperty]
        string name;

        [ObservableProperty]
        string level;

        [ObservableProperty]
        Student selectedStudent;
        public ObservableCollection<Student> Students { get; set; }

        private StudentData datahelper;
      
        public StudentViewModel()
        {
            Students = new ObservableCollection<Student>();
            datahelper = new StudentData();
            LoadData();
            //Students = datahelper.GetAllAsync().Result != null ? new ObservableCollection<Student>(datahelper.GetAllAsync().Result) : new ObservableCollection<Student>();

        }
        [RelayCommand]
        private async void UpdateStudent()
        {
            LoadData();
            foreach (var student in Students.ToList())
            {
                if (SelectedStudent == student)
                {
                    var NewStudent = new Student()
                    {
                        Age = Age,
                        Name = Name,
                        Level = Level,

                    };
                    await datahelper.UpdateAsync(student.StudentId, NewStudent);
                    LoadData();

                }
            }

        }
        [RelayCommand]
        private async Task DeleteStudent()
        {
            await datahelper.DeleteAsync(SelectedStudent.StudentId);
            LoadData();
        }
        [RelayCommand]
        private async Task AddStudent()
        {
            var student = new Student();
            student.Name = Name;
            student.Level = Level;
            student.Age = Age;
            if (student.Age > 20 && student.Level != "" && student.Name != "")
            {
               await datahelper.AddAsync(student);
                LoadData();
                Name = string.Empty;
                Level = string.Empty;
                Age = 0;
            }

        }
        //public void setData()
        //{
        //    Level = SelectedStudent.Level;
        //    Age = SelectedStudent.Age;
        //    Name = SelectedStudent.Name;

        //}
        public void LoadData()
        {
            Students.Clear();
            var students = datahelper.GetAllAsync().Result;
            foreach (var student in students)
            {
                Students.Add(student);
            }
        }
    }
}
