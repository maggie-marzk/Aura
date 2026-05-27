using System.Windows;
using AuraStoreManagement.ViewModels;

namespace AuraStoreManagement.Views
{
    public partial class LoginWindow : Window
    {
        private LoginViewModel _viewModel;

        public LoginWindow()
        {
            InitializeComponent();
            _viewModel = new LoginViewModel();
            DataContext = _viewModel;

            // Subscribe to events
            _viewModel.LoginSuccess += OnLoginSuccess;
            _viewModel.RegisterRequested += OnRegisterRequested;

            // Bind UI events
            LoginButton.Click += (s, e) =>
            {
                _viewModel.Username = UsernameBox.Text;
                _viewModel.Password = PasswordBox.Password;
                _viewModel.LoginCommand.Execute(null);
            };

            RegisterButton.Click += (s, e) => _viewModel.GoToRegisterCommand.Execute(null);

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

        private void OnLoginSuccess(Models.User user)
        {
            Dispatcher.Invoke(() =>
            {
                var dashboard = new DashboardWindow(user);
                dashboard.Show();
                Close();
            });
        }

        private void OnRegisterRequested()
        {
            var registerWindow = new RegisterWindow();
            registerWindow.ShowDialog();
        }
    }
}