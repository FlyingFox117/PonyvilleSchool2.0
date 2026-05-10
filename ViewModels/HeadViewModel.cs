using MvvmHelpers;
using PonyvilleSchool2._0.Core;
using PonyvilleSchool2._0.Services;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using static System.Formats.Asn1.AsnWriter;

namespace PonyvilleSchool2._0.ViewModels
{
    public class HeadViewModel : BaseViewModel
    {
        private readonly MainMenuViewModel _main; //MainMenuVM
        public SolidColorBrush HeaderBrush { get; } =
        new SolidColorBrush(Colors.LightPink); //Расцветка шапки

        private string _message;
        public string Message
        {
            get => _message;
            set { _message = value; OnPropertyChanged(); }
        } //Сообщение

        private int _availableTasksCount;
        public int AvailableTasksCount
        {
            get => _availableTasksCount;
            set { _availableTasksCount = value; OnPropertyChanged(); }
        }  //Кол-во доступных заданий
        public string UserAvatarUrl => AppState.Instance.CurrentUser.avatar;
        public ICommand OpenProfileCommand { get; }
        public ICommand LogoutCommand { get; }

        public HeadViewModel(MainMenuViewModel main) //Конструктор
        {
            _main = main;
            _main.PropertyChanged += (_, e) =>
            {
                if (e.PropertyName == nameof(MainMenuViewModel.SelectedCourse))
                    AnimateHeader();
            };
            Message = MessageService.GetWelcomeMessage();
            AppState.Instance.TaskCompleted += RefreshAvailableTasks;
            RefreshAvailableTasks();
            OpenProfileCommand = new RelayCommand(_ => OpenProfile());
            LogoutCommand = new RelayCommand(_ => Logout());
        }

        private void OpenProfile()
        {
            //Переход к профилю
        } //Открыть профиль
        private async Task Logout()
        {
            // Формируем путь к файлу сессии
            string appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            string sessionFile = Path.Combine(appData, "Ponyville School", "session.dat");

            // Удаляем файл, если он есть
            try
            {
                if (File.Exists(sessionFile))
                {
                    string token = File.ReadAllText(sessionFile);
                    await AppState.Instance.Supabase.DeleteToken(token);
                    File.Delete(sessionFile);
                }
            }
            catch (Exception ex)
            {
                // Опционально: можно вывести сообщение об ошибке
                System.Diagnostics.Debug.WriteLine($"Ошибка удаления сессии: {ex.Message}");
            }
            // Закрываем программу
            Application.Current.Shutdown();
        } //Выход из аккаунта
        public void ShowMessage(string text)
        {
            Message = text;
        } //Показать сообщение
        public void RefreshAvailableTasks() //Обновление кол-ва доступных заданий
        {
            AvailableTasksCount = AppState.Instance.CurrentUser.available;
        }
        public void ShowTaskCompletedMessage(int score)
        {
            string baseMsg = $"Задание завершено! +{score} баллов.";
            if (AvailableTasksCount > 0)
                Message = $"{baseMsg} У вас осталось задание на сегодня.";
            else
                Message = $"{baseMsg} Все задания на сегодня выполнены!";
        } //Показать сообщение о завершении
        private void AnimateHeader()
        {
            var newColor =
                _main.SelectedCourse == null
                ? Colors.LightPink
                : (Color)ColorConverter.ConvertFromString(_main.SelectedCourse.color);

            var animation = new ColorAnimation
            {
                To = newColor,
                Duration = TimeSpan.FromMilliseconds(400),
                EasingFunction = new QuadraticEase()
            };

            HeaderBrush.BeginAnimation(SolidColorBrush.ColorProperty, animation);
        } //Анимация шапки
    }
}
