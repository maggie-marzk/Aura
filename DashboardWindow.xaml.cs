using System.Windows;
using AuraStoreManagement.Models;
using AuraStoreManagement.ViewModels;

namespace AuraStoreManagement.Views
{
    public partial class DashboardWindow : Window
    {
        private DashboardViewModel _viewModel;

        public DashboardWindow(User currentUser)
        {
            InitializeComponent();
            _viewModel = new DashboardViewModel(currentUser);
            DataContext = _viewModel;

            PosButton.Click += (s, e) => _viewModel.NavigateToPosCommand.Execute(null);
            InventoryButton.Click += (s, e) => _viewModel.NavigateToInventoryCommand.Execute(null);
            HistoryButton.Click += (s, e) => _viewModel.NavigateToHistoryCommand.Execute(null);
            SignOutButton.Click += (s, e) => _viewModel.SignOutCommand.Execute(null);
        }
    }
}