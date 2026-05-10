using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PonyvilleSchool2._0.Core;

namespace PonyvilleSchool2._0.ViewModels
{
    public class StartViewModel : ViewModelBase
    {
        //Состояния окон для хранения значений
        private object _currentView;
        private LoginViewModel _loginVM;
        private RegisterViewModel _registerVM;
        public object CurrentView //Текущее окно (_loginVM, _registerVM)
        {
            get => _currentView;
            set { _currentView = value; OnPropertyChanged(); }
        }

        public StartViewModel() //Конструктор
        {
            ShowLogin();
        }

        public void ShowLogin(string? login = null, string? password = null) //Переключение на вид авторизации
        {
            _loginVM ??= new LoginViewModel(this);

            if (login != null)
            {
                _loginVM.Login = login;
                _loginVM.Password = password ?? "";
            }
            CurrentView = _loginVM ??= new LoginViewModel(this);
        }
        public void ShowRegister() //Переключение на вид регистрации
        {
            CurrentView = _registerVM ??= new RegisterViewModel(this);
        }
    }
}
