using PonyvilleSchool2._0.Core;
using PonyvilleSchool2._0.Models;
using PonyvilleSchool2._0.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.WebRequestMethods;

namespace PonyvilleSchool2._0.ViewModels
{ 
    public class CoursesViewModel : ViewModelBase
    {
        private readonly MainMenuViewModel _main;
        public bool _isLoading { get; set; } //Загрузка
        public bool IsLoading
        {
            get => _isLoading;
            set
            {
                _isLoading = value;
                OnPropertyChanged();
            }
        }
        public RelayCommand<Course> SelectCourseCommand { get; } //Выбор курса
        public async Task InitializeAsync()
        {
            IsLoading = true;

            var courses = await AppState.Instance.Supabase
                .GetCoursesData(AppState.Instance.CurrentUser.id);

            Courses.Clear();
            foreach (var c in courses)
                Courses.Add(c);

            IsLoading = false;
        }
        public async Task CourseReflesh()
        {
            int courseId = _main.SelectedCourse.id;
            int? userId = AppState.Instance.CurrentUser.id;
            var (completed, total) = await AppState.Instance.Supabase.GetCourseData(userId, courseId);
            if (completed != null && total != null)
            {
                var existing = Courses.FirstOrDefault(c => c.id == courseId);
                if (existing != null)
                {
                    existing.completed_tasks = completed;
                    existing.total_tasks = total;
                }
            }
        }
        public CoursesViewModel(MainMenuViewModel main) //Конструктор
        {
            _main = main;

            SelectCourseCommand = new RelayCommand<Course>(course =>
            {
                _main.SelectedCourse = course;
            });
            Courses = new ObservableCollection<Course>();
        }
        public ObservableCollection<Course> Courses { get; } //Массив курсов. Сам уведомляет об изменении, без OnPropertyChanged()
    }
}
