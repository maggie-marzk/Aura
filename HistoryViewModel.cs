using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using AuraStoreManagement.Models;

namespace AuraStoreManagement.ViewModels
{
    public class HistoryViewModel : BaseViewModel
    {
        private ObservableCollection<Transaction> _transactions;
        private ObservableCollection<TransactionItem> _selectedTransactionItems;
        private Transaction _selectedTransaction;
        private string _searchTerm;
        private DateTime? _startDate;
        private DateTime? _endDate;
        private bool _showDetails;
        private decimal _totalRevenue;

        public HistoryViewModel()
        {
            _transactions = new ObservableCollection<Transaction>();
            _selectedTransactionItems = new ObservableCollection<TransactionItem>();

            LoadTransactionsCommand = new RelayCommand(_ => LoadTransactions());
            ViewDetailsCommand = new RelayCommand(ViewDetails);
            CloseDetailsCommand = new RelayCommand(_ => CloseDetails());
            SearchCommand = new RelayCommand(_ => LoadTransactions());
            ClearFiltersCommand = new RelayCommand(_ => ClearFilters());

            StartDate = DateTime.Today.AddDays(-30);
            EndDate = DateTime.Today;
            LoadTransactions();
        }

        public ICommand LoadTransactionsCommand { get; }
        public ICommand ViewDetailsCommand { get; }
        public ICommand CloseDetailsCommand { get; }
        public ICommand SearchCommand { get; }
        public ICommand ClearFiltersCommand { get; }

        public ObservableCollection<Transaction> Transactions
        {
            get => _transactions;
            set => SetProperty(ref _transactions, value);
        }

        public ObservableCollection<TransactionItem> SelectedTransactionItems
        {
            get => _selectedTransactionItems;
            set => SetProperty(ref _selectedTransactionItems, value);
        }

        public Transaction SelectedTransaction
        {
            get => _selectedTransaction;
            set => SetProperty(ref _selectedTransaction, value);
        }

        public string SearchTerm
        {
            get => _searchTerm;
            set => SetProperty(ref _searchTerm, value);
        }

        public DateTime? StartDate
        {
            get => _startDate;
            set => SetProperty(ref _startDate, value);
        }

        public DateTime? EndDate
        {
            get => _endDate;
            set => SetProperty(ref _endDate, value);
        }

        public bool ShowDetails
        {
            get => _showDetails;
            set => SetProperty(ref _showDetails, value);
        }

        public decimal TotalRevenue
        {
            get => _totalRevenue;
            set => SetProperty(ref _totalRevenue, value);
        }

        public string TotalRevenueDisplay => $"Total Revenue: ${TotalRevenue:F2}";

        public void LoadTransactions()
        {
            using (var context = new AppDbContext())
            {
                var query = context.Transactions.AsQueryable();

                if (StartDate.HasValue)
                    query = query.Where(t => t.TransactionDate >= StartDate.Value);

                if (EndDate.HasValue)
                    query = query.Where(t => t.TransactionDate <= EndDate.Value.AddDays(1));

                if (!string.IsNullOrWhiteSpace(SearchTerm))
                {
                    query = query.Where(t => t.TransactionNumber.Contains(SearchTerm) ||
                                            t.CashierName.Contains(SearchTerm));
                }

                var transactions = query
                    .OrderByDescending(t => t.TransactionDate)
                    .ToList();

                Transactions = new ObservableCollection<Transaction>(transactions);
                TotalRevenue = transactions.Sum(t => t.Total);
            }
        }

        public void LoadTransactionItems(int transactionId)
        {
            using (var context = new AppDbContext())
            {
                var items = context.TransactionItems
                    .Where(i => i.TransactionId == transactionId)
                    .ToList();
                SelectedTransactionItems = new ObservableCollection<TransactionItem>(items);
            }
        }

        private void ViewDetails(object param)
        {
            var transaction = param as Transaction;
            if (transaction != null)
            {
                SelectedTransaction = transaction;
                LoadTransactionItems(transaction.Id);
                ShowDetails = true;
            }
        }

        private void CloseDetails()
        {
            ShowDetails = false;
            SelectedTransaction = null;
            SelectedTransactionItems?.Clear();
        }

        private void ClearFilters()
        {
            SearchTerm = "";
            StartDate = DateTime.Today.AddDays(-30);
            EndDate = DateTime.Today;
            LoadTransactions();
        }
    }
}