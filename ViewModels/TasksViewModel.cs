using PonyvilleSchool2._0.Core;
using PonyvilleSchool2._0.Models;
using PonyvilleSchool2._0.Services;
using PonyvilleSchool2._0.Views;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.DirectoryServices.ActiveDirectory;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace PonyvilleSchool2._0.ViewModels
{
    public class TasksViewModel : ViewModelBase
    {
        private readonly MainMenuViewModel _main; //MainMenuVM

        private int? _loadedCourseId = null; //Загруженный ранее курс
        public bool _isLoading { get; set; }
        public bool IsLoading //Загрузка списка заданий
        {
            get => _isLoading;
            set
            {
                _isLoading = value;
                OnPropertyChanged();
            }
        }

        public RelayCommand<CourseTask> OpenTaskCommand { get; } //Обработчик запуска задания

        public ObservableCollection<CourseTask> Tasks { get; } = new(); //Коллекция заданий
        public TasksViewModel(MainMenuViewModel main) //Конструктор
        {
            _main = main;
            OpenTaskCommand = new RelayCommand<CourseTask>(OpenTask); //Привящка команды запуска задания
        }
        public async Task LoadTasksAsync(bool isUpdate) //Загрузка заданий
        {
            var courseId = _main.SelectedCourse.id;
            var userProgress = _main.SelectedCourse.completed_tasks;

            if (_loadedCourseId == courseId && Tasks.Count > 0 && !isUpdate) //Если курс тот же - запрос не выполняется
                return;

            IsLoading = true;

            Tasks.Clear();

            var tasks = await AppState.Instance.Supabase
                .GetTasksData(courseId, AppState.Instance.CurrentUser.id);

            foreach (var t in tasks)
                Tasks.Add(t);

            _loadedCourseId = courseId;
            foreach (var t in Tasks)
            {
                if (t.result > 0)
                {
                    t.available = true; //Выполненое задание
                }
                else if (t.number == userProgress + 1)
                {
                    t.available = true; //Новое задание
                }
                else
                {
                    t.available = false; //Недоступное
                }
            }

            IsLoading = false;
        }
        private void OpenTask(CourseTask task) //Открытие задания
        {
            // 1. Пользователю сегодня задания недоступны
            if (AppState.Instance.CurrentUser.available == 0)
            {
                MessageBox.Show(
                    "На сегодня задания закончились.\nПриходи завтра!",
                    "Заданий нет",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                return;
            }

            // 2. Нарушена последовательность внутри курса
            if (!task.available)
            {
                MessageBox.Show(
                    "Сначала выполни предыдущее задание.",
                    "Задание недоступно",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            // 3. Если задание уже выполнялось (есть очки)
            if (task.result > 0)
            {
                var result = MessageBox.Show(
                    $"Это задание уже выполнялось.\nТвой результат: {task.result} очков.\n\nПройти ещё раз?",
                    "Повторное прохождение",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (result == MessageBoxResult.No)
                    return;
            }
            else
            {
                // 4. Новое задание
                var result = MessageBox.Show(
                    "Начать новое задание?",
                    "Новое задание",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (result == MessageBoxResult.No)
                    return;
            }

            // 5. Запуск окна задания
            var taskWindow = new TaskWindow(
                task,
                _main.SelectedCourse.color,
                _main.SelectedCourse.id,
                _main.SelectedCourse.score_image_url);
            taskWindow.Show();

            Application.Current.MainWindow.Hide();

            taskWindow.Closed += (_, __) =>
            {
                Application.Current.MainWindow.Show();
            };
        }
    }
}
