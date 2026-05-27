using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using AuraStoreManagement.Models;
using AuraStoreManagement.ViewModels;

namespace AuraStoreManagement.Views
{
    public partial class HistoryWindow : Window
    {
        private HistoryViewModel _viewModel;

        public HistoryWindow()
        {
            InitializeComponent();
            _viewModel = new HistoryViewModel();
            DataContext = _viewModel;

            Loaded += HistoryWindow_Loaded;

            // Bind buttons
            BackBtn.Click += (s, e) => GoBack();
            SearchBtn.Click += SearchTransactions;
            ClearBtn.Click += ClearFilters;
            ClosePopupBtn.Click += (s, e) => ClosePopup();
            PopupOverlay.MouseDown += (s, e) => ClosePopup();

            // Set default dates
            StartDatePicker.SelectedDate = DateTime.Today.AddDays(-30);
            EndDatePicker.SelectedDate = DateTime.Today;
        }

        private void HistoryWindow_Loaded(object sender, RoutedEventArgs e)
        {
            LoadTransactions();

            // Subscribe to ViewModel changes
            _viewModel.PropertyChanged += (s, args) =>
            {
                if (args.PropertyName == nameof(_viewModel.Transactions))
                    UpdateTransactionsList();
                if (args.PropertyName == nameof(_viewModel.TotalRevenue))
                    TotalRevenueText.Text = $"Total Revenue: ${_viewModel.TotalRevenue:F2}";
            };
        }

        private void LoadTransactions()
        {
            _viewModel.SearchTerm = SearchBox.Text;
            _viewModel.StartDate = StartDatePicker.SelectedDate;
            _viewModel.EndDate = EndDatePicker.SelectedDate;
            _viewModel.LoadTransactionsCommand.Execute(null);
        }

        private void UpdateTransactionsList()
        {
            TransactionsList.ItemsSource = _viewModel.Transactions;

            // Show empty state if no transactions
            EmptyStateText.Visibility = _viewModel.Transactions == null || _viewModel.Transactions.Count == 0
                ? Visibility.Visible : Visibility.Collapsed;

            // Attach click events
            TransactionsList.ItemContainerGenerator.StatusChanged += (s, args) =>
            {
                if (TransactionsList.ItemContainerGenerator.Status == System.Windows.Controls.Primitives.GeneratorStatus.ContainersGenerated)
                {
                    foreach (var item in TransactionsList.Items)
                    {
                        var container = TransactionsList.ItemContainerGenerator.ContainerFromItem(item) as ContentPresenter;
                        if (container != null)
                        {
                            var viewBtn = FindVisualChild<Button>(container, "ViewDetailsBtn");

                            if (viewBtn != null)
                            {
                                viewBtn.Click -= ViewDetailsClick;
                                viewBtn.Click += ViewDetailsClick;
                                viewBtn.Tag = item;
                            }

                            // Find the Border that contains the row (the parent of the ContentPresenter)
                            var rowBorder = FindParent<Border>(container);
                            if (rowBorder != null)
                            {
                                rowBorder.MouseLeftButtonUp -= RowClick;
                                rowBorder.MouseLeftButtonUp += RowClick;
                                rowBorder.Tag = item; // Store the transaction in the Tag
                            }
                        }
                    }
                }
            };
        }

        // Helper method to find parent of a specific type
        private T FindParent<T>(DependencyObject child) where T : DependencyObject
        {
            var parent = VisualTreeHelper.GetParent(child);
            while (parent != null)
            {
                if (parent is T found)
                    return found;
                parent = VisualTreeHelper.GetParent(parent);
            }
            return null;
        }

        private void ViewDetailsClick(object sender, RoutedEventArgs e)
        {
            var btn = sender as Button;
            var transaction = btn?.Tag as Transaction;
            if (transaction != null)
            {
                ShowTransactionDetails(transaction);
            }
        }

        private void RowClick(object sender, MouseButtonEventArgs e)
        {
            var border = sender as Border;
            var transaction = border?.Tag as Transaction;
            if (transaction != null)
            {
                ShowTransactionDetails(transaction);
            }
        }

        private void ShowTransactionDetails(Transaction transaction)
        {
            try
            {
                // Load items for this transaction (synchronous - no await)
                _viewModel.LoadTransactionItems(transaction.Id);

                // Populate details
                DetailTransactionId.Text = transaction.TransactionNumber;
                DetailDate.Text = transaction.FormattedDate;
                DetailCashier.Text = $"Cashier: {transaction.CashierName}";
                DetailPayment.Text = $"Payment: {transaction.PaymentMethod}";
                DetailTotal.Text = $"${transaction.Total:F2}";

                // Show items
                DetailsItemsList.ItemsSource = _viewModel.SelectedTransactionItems;

                // Show popup
                PopupOverlay.Visibility = Visibility.Visible;
                DetailsPopup.Visibility = Visibility.Visible;
                DetailsPopup.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading transaction details: {ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ClosePopup()
        {
            PopupOverlay.Visibility = Visibility.Collapsed;
            DetailsPopup.Visibility = Visibility.Collapsed;
        }

        private void SearchTransactions(object sender, RoutedEventArgs e)
        {
            LoadTransactions();
        }

        private void ClearFilters(object sender, RoutedEventArgs e)
        {
            SearchBox.Text = "";
            StartDatePicker.SelectedDate = DateTime.Today.AddDays(-30);
            EndDatePicker.SelectedDate = DateTime.Today;
            LoadTransactions();
        }

        private void GoBack()
        {
            var loginWindow = new LoginWindow();
            loginWindow.Show();
            this.Close();
        }

        private T FindVisualChild<T>(DependencyObject parent, string name) where T : FrameworkElement
        {
            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
            {
                var child = VisualTreeHelper.GetChild(parent, i);
                if (child is T element && (string.IsNullOrEmpty(name) || element.Name == name))
                    return element;

                var result = FindVisualChild<T>(child, name);
                if (result != null)
                    return result;
            }
            return null;
        }
    }
}