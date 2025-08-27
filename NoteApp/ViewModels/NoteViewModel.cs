using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using NoteApp.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace NoteApp.ViewModels
{
    public partial class NoteViewModel : ObservableObject
    {
        [ObservableProperty]
        private string noteDescription;

        [ObservableProperty]
        private string noteTitle;

        [ObservableProperty]
        private Note selectedNote;





        public ObservableCollection<Note> NoteList { get; set; }

        public NoteViewModel()
        {
            NoteList = new ObservableCollection<Note>();
        }
        [RelayCommand]
        private void UpdateNote()
        {
            foreach (var note in NoteList)
            {
                if (note == SelectedNote)
                {
                    var newNote = new Note
                    {
                        Title = NoteTitle,
                        Description = NoteDescription,


                    };
                    NoteList.Remove(note);
                    NoteList.Add(newNote);
                }


            }

            [RelayCommand]
            void DeleteNote()
            {
                if (SelectedNote != null)
                {
                    NoteList.Remove(SelectedNote);
                    NoteTitle = string.Empty;
                    NoteDescription = string.Empty;
                }
            }
            [RelayCommand]
            void AddNote()
            {
                var note = new Note
                {
                    NoteId = NoteList.Count + 1,
                    Title = NoteTitle,
                    Description = NoteDescription
                };
                NoteList.Add(note);
                NoteTitle = string.Empty;
                NoteDescription = string.Empty;

            }
        }
        public void setData()
        {
            NoteTitle = SelectedNote.Title;
            NoteDescription = SelectedNote.Description;
        }
    }
}
