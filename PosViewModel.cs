using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using AuraStoreManagement.Models;

namespace AuraStoreManagement.ViewModels
{
    public class PosViewModel : BaseViewModel
    {
        private readonly string _cashierName;
        private string _searchTerm;
        private ObservableCollection<Product> _products;
        private ObservableCollection<CartItem> _cart;
        private string _selectedPaymentMethod;
        private decimal _subtotal;
        private decimal _tax;
        private decimal _total;
        private bool _isProcessing;

        public PosViewModel(string cashierName)
        {
            _cashierName = cashierName;
            _cart = new ObservableCollection<CartItem>();
            _products = new ObservableCollection<Product>();
            _selectedPaymentMethod = "Cash";

            AddToCartCommand = new RelayCommand(AddToCart, CanAddToCart);
            RemoveFromCartCommand = new RelayCommand(RemoveFromCart);
            CompleteSaleCommand = new RelayCommand(CompleteSale, CanCompleteSale);
            ClearCartCommand = new RelayCommand(_ => ClearCart());

            LoadProducts();
        }

        public ICommand AddToCartCommand { get; }
        public ICommand RemoveFromCartCommand { get; }
        public ICommand CompleteSaleCommand { get; }
        public ICommand ClearCartCommand { get; }

        public string SearchTerm
        {
            get => _searchTerm;
            set
            {
                if (SetProperty(ref _searchTerm, value))
                    LoadProducts();
            }
        }

        public ObservableCollection<Product> Products
        {
            get => _products;
            set => SetProperty(ref _products, value);
        }

        public ObservableCollection<CartItem> Cart
        {
            get => _cart;
            set => SetProperty(ref _cart, value);
        }

        public string SelectedPaymentMethod
        {
            get => _selectedPaymentMethod;
            set => SetProperty(ref _selectedPaymentMethod, value);
        }

        public decimal Subtotal
        {
            get => _subtotal;
            set => SetProperty(ref _subtotal, value);
        }

        public decimal Tax
        {
            get => _tax;
            set => SetProperty(ref _tax, value);
        }

        public decimal Total
        {
            get => _total;
            set => SetProperty(ref _total, value);
        }

        public bool IsProcessing
        {
            get => _isProcessing;
            set => SetProperty(ref _isProcessing, value);
        }

        public string CashierName => _cashierName;
        public int CartCount => Cart.Count;
        public string CartCountDisplay => CartCount > 0 ? $"({CartCount})" : "";

        private void LoadProducts()
        {
            using (var context = new AppDbContext())
            {
                var query = context.Products.AsQueryable();

                if (!string.IsNullOrWhiteSpace(SearchTerm))
                {
                    query = query.Where(p => p.Name.Contains(SearchTerm) ||
                                            p.SKU.Contains(SearchTerm) ||
                                            (p.Barcode != null && p.Barcode.Contains(SearchTerm)));
                }

                Products = new ObservableCollection<Product>(query.OrderBy(p => p.Name).ToList());
            }
        }

        private bool CanAddToCart(object param)
        {
            var product = param as Product;
            return product != null && product.Quantity > 0;
        }

        private void AddToCart(object param)
        {
            var product = param as Product;
            if (product == null) return;

            var cartItem = Cart.FirstOrDefault(c => c.ProductId == product.Id);
            if (cartItem != null)
            {
                if (cartItem.Quantity < product.Quantity)
                    cartItem.Quantity++;
            }
            else
            {
                Cart.Add(new CartItem
                {
                    ProductId = product.Id,
                    ProductName = product.Name,
                    UnitPrice = product.Price,
                    Quantity = 1,
                    AvailableStock = product.Quantity,
                    ImageUrl = product.ImageUrl
                });
            }

            UpdateTotals();
            OnPropertyChanged(nameof(CartCount));
            OnPropertyChanged(nameof(CartCountDisplay));
        }

        private void RemoveFromCart(object param)
        {
            var item = param as CartItem;
            if (item == null) return;

            if (item.Quantity > 1)
                item.Quantity--;
            else
                Cart.Remove(item);

            UpdateTotals();
            OnPropertyChanged(nameof(CartCount));
            OnPropertyChanged(nameof(CartCountDisplay));
        }

        private void ClearCart()
        {
            Cart.Clear();
            UpdateTotals();
            OnPropertyChanged(nameof(CartCount));
            OnPropertyChanged(nameof(CartCountDisplay));
        }

        // تم تغييرها إلى public
        public void UpdateTotals()
        {
            Subtotal = Cart.Sum(i => i.UnitPrice * i.Quantity);
            Tax = Subtotal * 0.14m;
            Total = Subtotal + Tax;
        }

        private bool CanCompleteSale(object param)
        {
            return Cart.Any() && Total > 0 && !IsProcessing;
        }

        private void CompleteSale(object param)
        {
            if (IsProcessing) return;

            IsProcessing = true;

            try
            {
                using (var context = new AppDbContext())
                {
                    // Verify stock before processing
                    foreach (var cartItem in Cart)
                    {
                        var product = context.Products.Find(cartItem.ProductId);
                        if (product == null || product.Quantity < cartItem.Quantity)
                        {
                            System.Windows.MessageBox.Show($"Not enough stock for {cartItem.ProductName}",
                                "Stock Error", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Warning);
                            IsProcessing = false;
                            return;
                        }
                    }

                    // Create transaction
                    var transactionNumber = "TX" + DateTime.Now.ToString("yyyyMMddHHmmss");

                    var transaction = new Transaction
                    {
                        TransactionNumber = transactionNumber,
                        TransactionDate = DateTime.Now,
                        CashierName = _cashierName,
                        PaymentMethod = SelectedPaymentMethod,
                        Subtotal = Subtotal,
                        Tax = Tax,
                        Total = Total
                    };

                    // Save transaction first
                    context.Transactions.Add(transaction);
                    context.SaveChanges();

                    // Update stock and create transaction items
                    foreach (var cartItem in Cart)
                    {
                        var product = context.Products.Find(cartItem.ProductId);
                        product.Quantity -= cartItem.Quantity;

                        var transactionItem = new TransactionItem
                        {
                            TransactionId = transaction.Id,
                            ProductId = product.Id,
                            ProductName = product.Name,
                            Quantity = cartItem.Quantity,
                            UnitPrice = product.Price,
                            TotalPrice = product.Price * cartItem.Quantity
                        };

                        context.TransactionItems.Add(transactionItem);
                    }

                    context.SaveChanges();

                    // Build receipt message
                    var receipt = "╔══════════════════════════════════╗\n";
                    receipt += "║           AURA STORE              ║\n";
                    receipt += "╚══════════════════════════════════╝\n\n";
                    receipt += $"Transaction: {transactionNumber}\n";
                    receipt += $"Cashier: {_cashierName}\n";
                    receipt += $"Date: {DateTime.Now:MMM dd, yyyy HH:mm}\n";
                    receipt += $"Payment: {SelectedPaymentMethod}\n";
                    receipt += "\n━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n";
                    receipt += "ITEMS:\n";
                    receipt += "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n";

                    foreach (var item in Cart)
                    {
                        receipt += $"{item.ProductName}\n";
                        receipt += $"  {item.Quantity} x ${item.UnitPrice:F2} = ${item.UnitPrice * item.Quantity:F2}\n";
                    }

                    receipt += "\n━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n";
                    receipt += $"Subtotal:    ${Subtotal:F2}\n";
                    receipt += $"VAT (14%):   ${Tax:F2}\n";
                    receipt += $"TOTAL:       ${Total:F2}\n";
                    receipt += "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n";
                    receipt += "\n      Thank you for shopping!\n";
                    receipt += "         Have a great day!\n";

                    System.Windows.MessageBox.Show(receipt, "Sale Complete",
                        System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);

                    // Clear cart and refresh products
                    ClearCart();
                    LoadProducts();
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Error processing sale: {ex.Message}", "Error",
                    System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
            }
            finally
            {
                IsProcessing = false;
            }
        }
    }

    public class CartItem : BaseViewModel
    {
        private int _quantity;

        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public decimal UnitPrice { get; set; }
        public int AvailableStock { get; set; }
        public string ImageUrl { get; set; }

        public int Quantity
        {
            get => _quantity;
            set
            {
                if (SetProperty(ref _quantity, value))
                {
                    OnPropertyChanged(nameof(Total));
                }
            }
        }

        public decimal Total => UnitPrice * Quantity;
    }
}