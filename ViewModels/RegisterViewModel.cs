using PonyvilleSchool2._0.Core;
using PonyvilleSchool2._0.Models;
using PonyvilleSchool2._0.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace PonyvilleSchool2._0.ViewModels
{
    public class RegisterViewModel : ViewModelBase
    {
        private readonly StartViewModel _startVM;

        public string Login { get; set; } = ""; //Значение логина для регистрации
        public string Name { get; set; } = ""; //Значение имени для регистрации
        public string Password { get; set; } = ""; //Значение пароля для регистрации
        public string ConfirmPassword { get; set; } = ""; //Повтор пароля

        public RelayCommand RegisterCommand { get; } //Обработчик регистрации
        public RelayCommand GoToLoginCommand { get; } //Обработчик возврата к авторизации

        public RegisterViewModel(StartViewModel startVM)
        {
            _startVM = startVM;

            RegisterCommand = new RelayCommand(_ => RegisterUser());
            GoToLoginCommand = new RelayCommand(_ => _startVM.ShowLogin());
        } //Конструктор
        private async void RegisterUser() //Регистрация пользователя
        {
            if (string.IsNullOrWhiteSpace(Login) ||
                string.IsNullOrWhiteSpace(Name) ||
                string.IsNullOrWhiteSpace(Password) ||
                string.IsNullOrWhiteSpace(ConfirmPassword))
            {
                MessageBox.Show("Заполните все поля!");
                return;
            }

            if (Password.Length < 8)
            {
                MessageBox.Show("Пароль должен быть минимум 8 символов");
                return;
            }

            if (Password != ConfirmPassword)
            {
                MessageBox.Show("Пароли не совпадают");
                return;
            }

            bool success = await AppState.Instance.Supabase.RegisterUser(Login, Password, Name);

            if (!success)
            {
                MessageBox.Show("Пользователь уже существует");
                return;
            }

            MessageBox.Show("Регистрация успешна!");
            _startVM.ShowLogin(Login, Password);
        }
    }
}
