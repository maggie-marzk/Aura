using System;
using System.Linq;
using System.Windows.Input;
using AuraStoreManagement.Models;

namespace AuraStoreManagement.ViewModels
{
    public class LoginViewModel : BaseViewModel
    {
        private string _username;
        private string _password;
        private string _errorMessage;
        private bool _isLoading;
        private User _currentUser;

        public LoginViewModel()
        {
            LoginCommand = new RelayCommand(_ => Login(), _ => CanLogin);
            GoToRegisterCommand = new RelayCommand(_ => GoToRegister());
        }

        public ICommand LoginCommand { get; }
        public ICommand GoToRegisterCommand { get; }

        public string Username
        {
            get => _username;
            set => SetProperty(ref _username, value);
        }

        public string Password
        {
            get => _password;
            set => SetProperty(ref _password, value);
        }

        public string ErrorMessage
        {
            get => _errorMessage;
            set => SetProperty(ref _errorMessage, value);
        }

        public bool IsLoading
        {
            get => _isLoading;
            set => SetProperty(ref _isLoading, value);
        }

        public User CurrentUser => _currentUser;

        public bool CanLogin => !string.IsNullOrWhiteSpace(Username) && !string.IsNullOrWhiteSpace(Password) && !IsLoading;

        public event Action<User> LoginSuccess;
        public event Action RegisterRequested;

        public void Login()
        {
            if (!CanLogin) return;

            IsLoading = true;
            ErrorMessage = string.Empty;

            try
            {
                using (var context = new AppDbContext())
                {
                    var user = context.Users
                        .FirstOrDefault(u => u.Username == Username && u.PasswordHash == Password);

                    if (user != null)
                    {
                        _currentUser = user;
                        LoginSuccess?.Invoke(user);
                    }
                    else
                    {
                        ErrorMessage = "Invalid username or password";
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Database error: {ex.Message}";
            }
            finally
            {
                IsLoading = false;
            }
        }

        private void GoToRegister()
        {
            RegisterRequested?.Invoke();
        }
    }
}