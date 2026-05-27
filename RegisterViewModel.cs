using System;
using System.Linq;
using System.Windows.Input;
using AuraStoreManagement.Models;

namespace AuraStoreManagement.ViewModels
{
    public class RegisterViewModel : BaseViewModel
    {
        private string _username;
        private string _password;
        private string _confirmPassword;
        private string _selectedRole;
        private string _errorMessage;
        private bool _isLoading;

        public RegisterViewModel()
        {
            SelectedRole = "Cashier";
            RegisterCommand = new RelayCommand(_ => Register(), _ => CanRegister);
            CancelCommand = new RelayCommand(_ => Cancel());
        }

        public ICommand RegisterCommand { get; }
        public ICommand CancelCommand { get; }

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

        public string ConfirmPassword
        {
            get => _confirmPassword;
            set => SetProperty(ref _confirmPassword, value);
        }

        public string SelectedRole
        {
            get => _selectedRole;
            set => SetProperty(ref _selectedRole, value);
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

        public bool CanRegister => !string.IsNullOrWhiteSpace(Username) &&
                                    !string.IsNullOrWhiteSpace(Password) &&
                                    Password == ConfirmPassword &&
                                    !IsLoading;

        public event Action RegistrationSuccess;
        public event Action Cancelled;

        public void Register()
        {
            if (!CanRegister) return;

            IsLoading = true;
            ErrorMessage = string.Empty;

            try
            {
                using (var context = new AppDbContext())
                {
                    // Check if username exists
                    var existingUser = context.Users
                        .FirstOrDefault(u => u.Username == Username);

                    if (existingUser != null)
                    {
                        ErrorMessage = "Username already exists";
                        return;
                    }

                    // Create new user
                    var newUser = new User
                    {
                        Username = Username,
                        PasswordHash = Password,
                        Role = SelectedRole
                    };

                    context.Users.Add(newUser);
                    context.SaveChanges();

                    RegistrationSuccess?.Invoke();
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Registration error: {ex.Message}";
            }
            finally
            {
                IsLoading = false;
            }
        }

        private void Cancel()
        {
            Cancelled?.Invoke();
        }
    }
}