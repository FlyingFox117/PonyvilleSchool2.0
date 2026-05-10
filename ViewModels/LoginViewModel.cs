using PonyvilleSchool2._0.Core;
using PonyvilleSchool2._0.Services;
using PonyvilleSchool2._0.Views;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace PonyvilleSchool2._0.ViewModels
{
    public class LoginViewModel : ViewModelBase
    {
        private readonly StartViewModel _startVM;

        public string Login { get; set; } = ""; //Значение логина
        public string Password { get; set; } = ""; //Значение пароля

        public RelayCommand LoginCommand { get; } //Обработчик авторизации
        public RelayCommand GoToRegisterCommand { get; } //Обработчик перехода к регистрации

        public LoginViewModel(StartViewModel startVM) //Конструктор
        {
            _startVM = startVM;

            LoginCommand = new RelayCommand(_ => LoginUser());
            GoToRegisterCommand = new RelayCommand(_ => _startVM.ShowRegister());
        } 
        private async void LoginUser() //Авторизация пользователя
        {
            if (string.IsNullOrWhiteSpace(Login) ||
                string.IsNullOrWhiteSpace(Password))
            {
                MessageBox.Show("Заполните все поля!");
                return;
            }

            try
            {
                var user = await AppState.Instance.Supabase.AuthenticateUser(Login, Password);

                if (!user)
                {
                    MessageBox.Show("Неверный логин или пароль");
                    return;
                }
                
                if (AppState.Instance.CurrentUser.role == "administrator") //Вход, если администратор
                {
                    //Ниже - проверка, если программа учебной версии и не имеет администратора
                    var adminWindowType = Type.GetType("PonyvilleSchool2._0.Views.AdminWindow");

                    if (adminWindowType != null)
                    {
                        MessageBox.Show($"Вы вошли в систему как администратор. С возвращением!");

                        var admin = new AdminWindow();
                        admin.Show();
                        Application.Current.MainWindow = admin;

                        Application.Current.Windows //Закрытие окна авторизации
                            .OfType<StartWindow>()
                            .FirstOrDefault()?
                            .Close();
                        return;
                    }
                }

                MessageBox.Show($"Добро пожаловать, {AppState.Instance.CurrentUser.name}!");

                var main = new MainMenuWindow(); //Запуск главного окна
                main.Show();

                Guid token = Guid.NewGuid();

                await AppState.Instance.Supabase.CreateToken(token, AppState.Instance.CurrentUser.id); //Сохранение токена в БД

                SaveTokenLocally(token.ToString()); //Сохранение токена локально

                //Новое окно программы становится главное меню,
                //авторизация полностью уходит
                Application.Current.MainWindow = main;

                Application.Current.Windows //Закрытие окна авторизации
                    .OfType<StartWindow>()
                    .FirstOrDefault()?
                    .Close();
            }
            catch
            {
                MessageBox.Show("Неверный логин или пароль");
                return;
            }
        }
        private void SaveTokenLocally(string token) //Сохранение токена для авторизации
        {
            string appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            string folder = Path.Combine(appData, "Ponyville School");
            Directory.CreateDirectory(folder);

            File.WriteAllText(Path.Combine(folder, "session.dat"), token);
        } 
    }
}
