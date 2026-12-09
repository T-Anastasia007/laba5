using System.Collections.ObjectModel;
using System.ComponentModel;
using Model;

namespace ViewModel
{
    public class StudentViewModel : INotifyPropertyChanged
    {
        private int _id = 0;
        public event PropertyChangedEventHandler PropertyChanged;

        public ObservableCollection<Student> Students { get; set; }
        public RelayCommand AddNewStudentCommand { get; set; }
        public RelayCommand RemoveStudentCommand { get; set; }

        public StudentViewModel()
        {
            Students = new ObservableCollection<Student>();
            NewStudent = new Student();

            AddNewStudentCommand = new RelayCommand(AddStudent);
            RemoveStudentCommand = new RelayCommand(RemoveStudent);
        }

        private Student _currentStudent;
        public Student CurrentStudent
        {
            get
            {
                return _currentStudent;
            }
            set
            {
                _currentStudent = value;
                OnPropertyChanged("SelectedStudent");
            }
        }
        private Student _newStudent;
        public Student NewStudent
        {
            get
            {
                return _newStudent;
            }
            set
            {
                _newStudent = value;
                OnPropertyChanged("NewStudent");
            }
        }

        private void AddStudent()
        {
            if (string.IsNullOrWhiteSpace(NewStudent.Name) || string.IsNullOrWhiteSpace(NewStudent.Speciality) || string.IsNullOrWhiteSpace(NewStudent.Group))
            {
                return;
            }
            NewStudent.Id = _id++;
            Students.Add(NewStudent);
            NewStudent = new Student();
        }

        private void RemoveStudent()
        {
            if (CurrentStudent != null)
            {
                Students.Remove(CurrentStudent);
            }
        }

        private void OnPropertyChanged(string name) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}