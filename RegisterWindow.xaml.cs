using System.Windows;
using AuraStoreManagement.ViewModels;

namespace AuraStoreManagement.Views
{
    public partial class RegisterWindow : Window
    {
        private readonly RegisterViewModel _viewModel;

        public RegisterWindow()
        {
            InitializeComponent();
            _viewModel = new RegisterViewModel();
            DataContext = _viewModel;

            // Subscribe to events
            _viewModel.RegistrationSuccess += OnRegistrationSuccess;
            _viewModel.Cancelled += OnCancelled;

            // Bind UI events
            RegisterButton.Click += (s, e) =>
            {
                _viewModel.Username = UsernameBox.Text;
                _viewModel.Password = PasswordBox.Password;
                _viewModel.ConfirmPassword = ConfirmPasswordBox.Password;
                _viewModel.SelectedRole = AdminRadio.IsChecked == true ? "Admin" : "Cashier";
                _viewModel.RegisterCommand.Execute(null);
            };

            CancelButton.Click += (s, e) => _viewModel.CancelCommand.Execute(null);

            // Bind error message
            _viewModel.PropertyChanged += (s, e) =>
            {
                if (e.PropertyName == nameof(_viewModel.ErrorMessage))
                {
                    ErrorText.Text = _viewModel.ErrorMessage;
                    ErrorText.Visibility = string.IsNullOrEmpty(_viewModel.ErrorMessage)
                        ? Visibility.Collapsed : Visibility.Visible;
                }
            };
        }

        private void OnRegistrationSuccess()
        {
            Dispatcher.Invoke(() =>
            {
                MessageBox.Show("Account created successfully! Please login.", "Success",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                Close();
            });
        }

        private void OnCancelled()
        {
            Dispatcher.Invoke(() => Close());
        }
    }
}