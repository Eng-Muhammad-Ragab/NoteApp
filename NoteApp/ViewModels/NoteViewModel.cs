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
    public class NoteViewModel : INotifyPropertyChanged
    {
       private string _noteDescription;
        private string _noteTitle;
        private Note _selectedNote;
        public string NoteTitle
        {
            get =>  _noteTitle;
            set
            {
                if (_noteTitle != value)
                { 
                    _noteTitle = value;
                    OnPropertyChanged(NoteTitle);
                }
            }
        }
        public string NoteDescription
        {
            get=> _noteDescription;
            set
            {
                if (_noteDescription != value)
                {
                    _noteDescription = value;
                    OnPropertyChanged(NoteDescription);
                }
            }
        }

        public Note SelectedNote
        {
            get => _selectedNote; 
            set
            {
                if (value != null)
                { _selectedNote = value;
                    NoteTitle = _selectedNote.Title;
                    NoteDescription = _selectedNote.Description;
                    
                }
            }
        }

        public ObservableCollection<Note> NoteList { get; set; }
        public ICommand AddNoteCommand
        {
            get;
        }
        public ICommand DeleteNoteCommand { get; }
        public ICommand UpdateNoteCommand { get;  }

        public NoteViewModel()
        {
            NoteList = new ObservableCollection<Note>();
            AddNoteCommand = new Command(AddNote);
            DeleteNoteCommand = new Command(DeleteNote);
            UpdateNoteCommand = new Command(UpdateNote);
        }

        private void UpdateNote()
        {
            throw new NotImplementedException();
        }

        private void DeleteNote()
        {
            if (SelectedNote != null)
            {
                NoteList.Remove(SelectedNote);
                NoteTitle = string.Empty;
                NoteDescription = string.Empty;
            }
        }

        private void AddNote()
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

        public event PropertyChangedEventHandler? PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName]string propertyName=null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
