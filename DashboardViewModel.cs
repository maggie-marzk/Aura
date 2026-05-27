using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using AuraStoreManagement.Models;

namespace AuraStoreManagement.ViewModels
{
    public class DashboardViewModel : BaseViewModel
    {
        private readonly AppDbContext _context;
        private readonly User _currentUser;
        private decimal _todayRevenue;
        private decimal _totalRevenue;
        private int _todayTransactions;
        private int _totalTransactions;
        private int _totalProducts;
        private int _lowStockCount;
        private ObservableCollection<RecentTransaction> _recentTransactions;

        public DashboardViewModel(User currentUser)
        {
            _context = new AppDbContext();
            _currentUser = currentUser;
            _recentTransactions = new ObservableCollection<RecentTransaction>();

            NavigateToPosCommand = new RelayCommand(_ => NavigateToPos());
            NavigateToInventoryCommand = new RelayCommand(_ => NavigateToInventory());
            NavigateToHistoryCommand = new RelayCommand(_ => NavigateToHistory());
            SignOutCommand = new RelayCommand(_ => SignOut());

            LoadDashboardData();
        }

        public ICommand NavigateToPosCommand { get; }
        public ICommand NavigateToInventoryCommand { get; }
        public ICommand NavigateToHistoryCommand { get; }
        public ICommand SignOutCommand { get; }

        public decimal TodayRevenue
        {
            get => _todayRevenue;
            set => SetProperty(ref _todayRevenue, value);
        }

        public decimal TotalRevenue
        {
            get => _totalRevenue;
            set => SetProperty(ref _totalRevenue, value);
        }

        public int TodayTransactions
        {
            get => _todayTransactions;
            set => SetProperty(ref _todayTransactions, value);
        }

        public int TotalTransactions
        {
            get => _totalTransactions;
            set => SetProperty(ref _totalTransactions, value);
        }

        public int TotalProducts
        {
            get => _totalProducts;
            set => SetProperty(ref _totalProducts, value);
        }

        public int LowStockCount
        {
            get => _lowStockCount;
            set => SetProperty(ref _lowStockCount, value);
        }

        public ObservableCollection<RecentTransaction> RecentTransactions
        {
            get => _recentTransactions;
            set => SetProperty(ref _recentTransactions, value);
        }

        public string UserName => _currentUser?.Username ?? "User";
        public string UserRole => _currentUser?.Role ?? "Cashier";

        private async void LoadDashboardData()
        {
            await Task.Run(() =>
            {
                var today = DateTime.Today;

                TodayRevenue = _context.Transactions
                    .Where(t => t.TransactionDate >= today)
                    .Sum(t => (decimal?)t.Total) ?? 0;

                TotalRevenue = _context.Transactions.Sum(t => (decimal?)t.Total) ?? 0;

                TodayTransactions = _context.Transactions
                    .Count(t => t.TransactionDate >= today);

                TotalTransactions = _context.Transactions.Count();

                TotalProducts = _context.Products.Count();

                LowStockCount = _context.Products
                    .Count(p => p.Quantity > 0 && p.Quantity <= p.LowStockThreshold);

                var recent = _context.Transactions
                    .OrderByDescending(t => t.TransactionDate)
                    .Take(5)
                    .Select(t => new RecentTransaction
                    {
                        TransactionId = t.TransactionNumber,
                        Date = t.TransactionDate,
                        Cashier = t.CashierName,
                        Amount = t.Total
                    })
                    .ToList();

                System.Windows.Application.Current.Dispatcher.Invoke(() =>
                {
                    RecentTransactions.Clear();
                    foreach (var item in recent)
                        RecentTransactions.Add(item);
                });
            });
        }

        private void NavigateToPos()
        {
            var posWindow = new Views.PosWindow(_currentUser.Username);
            posWindow.Show();
            System.Windows.Application.Current.MainWindow?.Close();
        }

        private void NavigateToInventory()
        {
            if (_currentUser.Role != "Admin")
            {
                System.Windows.MessageBox.Show("Only Admin can access Inventory!", "Access Denied",
                    System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Warning);
                return;
            }
            var inventoryWindow = new Views.InventoryWindow();
            inventoryWindow.Show();
            System.Windows.Application.Current.MainWindow?.Close();
        }

        private void NavigateToHistory()
        {
            var historyWindow = new Views.HistoryWindow();
            historyWindow.Show();
            System.Windows.Application.Current.MainWindow?.Close();
        }

        private void SignOut()
        {
            var loginWindow = new Views.LoginWindow();
            loginWindow.Show();
            System.Windows.Application.Current.MainWindow?.Close();
        }
    }

    public class RecentTransaction
    {
        public string TransactionId { get; set; }
        public DateTime Date { get; set; }
        public string Cashier { get; set; }
        public decimal Amount { get; set; }
        public string FormattedDate => Date.ToString("MMM dd, yyyy HH:mm");
        public string FormattedAmount => $"${Amount:F2}";
    }
}