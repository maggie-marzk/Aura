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
    public partial class InventoryWindow : Window
    {
        private InventoryViewModel _viewModel;
        private int _editingProductId = 0;

        public InventoryWindow()
        {
            InitializeComponent();
            _viewModel = new InventoryViewModel();
            DataContext = _viewModel;

            Loaded += InventoryWindow_Loaded;

            // Bind buttons - تأكد من وجود هذه الأزرار في الـ XAML
            BackBtn.Click += (s, e) => GoBack();
            SaveBtn.Click += SaveProduct;
            CancelBtn.Click += CancelEdit;
            SearchBox.TextChanged += (s, e) => _viewModel.SearchTerm = SearchBox.Text;
        }

        private void InventoryWindow_Loaded(object sender, RoutedEventArgs e)
        {
            LoadProducts();
            UpdateStats();

            // Subscribe to ViewModel changes
            _viewModel.PropertyChanged += (s, args) =>
            {
                if (args.PropertyName == nameof(_viewModel.Products))
                    UpdateStats();
                if (args.PropertyName == nameof(_viewModel.ErrorMessage))
                    ShowError(_viewModel.ErrorMessage);
                if (args.PropertyName == nameof(_viewModel.SuccessMessage))
                    ShowSuccess(_viewModel.SuccessMessage);
            };
        }

        private void LoadProducts()
        {
            ProductsList.ItemsSource = _viewModel.Products;

            // Attach click events to dynamically created buttons
            ProductsList.ItemContainerGenerator.StatusChanged += (s, args) =>
            {
                if (ProductsList.ItemContainerGenerator.Status == System.Windows.Controls.Primitives.GeneratorStatus.ContainersGenerated)
                {
                    foreach (var item in ProductsList.Items)
                    {
                        var container = ProductsList.ItemContainerGenerator.ContainerFromItem(item) as ContentPresenter;
                        if (container != null)
                        {
                            var editBtn = FindVisualChild<Button>(container, "EditBtn");
                            var deleteBtn = FindVisualChild<Button>(container, "DeleteBtn");

                            if (editBtn != null)
                            {
                                editBtn.Click -= EditProductClick;
                                editBtn.Click += EditProductClick;
                            }
                            if (deleteBtn != null)
                            {
                                deleteBtn.Click -= DeleteProductClick;
                                deleteBtn.Click += DeleteProductClick;
                            }
                        }
                    }
                }
            };
        }

        private void UpdateStats()
        {
            var products = _viewModel.Products;
            if (products != null)
            {
                TotalProductsCount.Text = products.Count.ToString();
                LowStockCount.Text = products.Count(p => p.IsLowStock && p.Quantity > 0).ToString();
                OutOfStockCount.Text = products.Count(p => p.Quantity <= 0).ToString();
            }
        }

        private void EditProductClick(object sender, RoutedEventArgs e)
        {
            var btn = sender as Button;
            var product = btn?.Tag as Product;
            if (product != null)
            {
                _editingProductId = product.Id;
                FormTitle.Text = "✏️ EDIT PRODUCT";
                EditNameBox.Text = product.Name;
                EditSkuBox.Text = product.SKU;
                EditPriceBox.Text = product.Price.ToString("0.00");
                EditQuantityBox.Text = product.Quantity.ToString();
                EditThresholdBox.Text = product.LowStockThreshold.ToString();
                EditBarcodeBox.Text = product.Barcode;
                EditImageUrlBox.Text = product.ImageUrl;
            }
        }

        private void DeleteProductClick(object sender, RoutedEventArgs e)
        {
            var btn = sender as Button;
            var product = btn?.Tag as Product;
            if (product != null)
            {
                var result = MessageBox.Show($"Are you sure you want to delete {product.Name}?", "Confirm Delete",
                    MessageBoxButton.YesNo, MessageBoxImage.Warning);

                if (result == MessageBoxResult.Yes)
                {
                    _viewModel.DeleteProductCommand.Execute(product);
                    ClearForm();
                    LoadProducts();
                }
            }
        }

        private void SaveProduct(object sender, RoutedEventArgs e)
        {
            // Validate inputs
            if (string.IsNullOrWhiteSpace(EditNameBox.Text))
            {
                ShowError("Product Name is required");
                return;
            }

            if (string.IsNullOrWhiteSpace(EditSkuBox.Text))
            {
                ShowError("SKU is required");
                return;
            }

            if (!decimal.TryParse(EditPriceBox.Text, out decimal price) || price < 0)
            {
                ShowError("Valid Price is required");
                return;
            }

            if (!int.TryParse(EditQuantityBox.Text, out int quantity) || quantity < 0)
            {
                ShowError("Valid Quantity is required");
                return;
            }

            if (!int.TryParse(EditThresholdBox.Text, out int threshold) || threshold < 0)
            {
                ShowError("Valid Low Stock Threshold is required");
                return;
            }

            // Create or update product
            var product = new Product
            {
                Id = _editingProductId,
                Name = EditNameBox.Text.Trim(),
                SKU = EditSkuBox.Text.Trim().ToUpper(),
                Price = price,
                Quantity = quantity,
                LowStockThreshold = threshold,
                Barcode = EditBarcodeBox.Text.Trim(),
                ImageUrl = EditImageUrlBox.Text.Trim()
            };

            if (_editingProductId > 0)
            {
                // Update existing product
                using (var context = new AppDbContext())
                {
                    var existingProduct = context.Products.Find(_editingProductId);
                    if (existingProduct != null)
                    {
                        existingProduct.Name = product.Name;
                        existingProduct.SKU = product.SKU;
                        existingProduct.Price = product.Price;
                        existingProduct.Quantity = product.Quantity;
                        existingProduct.LowStockThreshold = product.LowStockThreshold;
                        existingProduct.Barcode = product.Barcode;
                        existingProduct.ImageUrl = product.ImageUrl;
                        context.SaveChanges();
                    }
                }
                ShowSuccess("Product updated successfully!");
            }
            else
            {
                // Add new product
                using (var context = new AppDbContext())
                {
                    context.Products.Add(product);
                    context.SaveChanges();
                }
                ShowSuccess("Product added successfully!");
            }

            // Refresh the products list
            _viewModel.LoadProductsCommand.Execute(null);
            ClearForm();
        }

        private void CancelEdit(object sender, RoutedEventArgs e)
        {
            ClearForm();
        }

        private void ClearForm()
        {
            _editingProductId = 0;
            FormTitle.Text = "➕ ADD NEW PRODUCT";
            EditNameBox.Text = "";
            EditSkuBox.Text = "";
            EditPriceBox.Text = "";
            EditQuantityBox.Text = "";
            EditThresholdBox.Text = "5";
            EditBarcodeBox.Text = "";
            EditImageUrlBox.Text = "";
            HideMessages();
        }

        private void ShowError(string message)
        {
            ErrorText.Text = message;
            ErrorText.Visibility = Visibility.Visible;
            SuccessText.Visibility = Visibility.Collapsed;

            var timer = new System.Windows.Threading.DispatcherTimer();
            timer.Interval = TimeSpan.FromSeconds(3);
            timer.Tick += (s, args) => { ErrorText.Visibility = Visibility.Collapsed; timer.Stop(); };
            timer.Start();
        }

        private void ShowSuccess(string message)
        {
            SuccessText.Text = message;
            SuccessText.Visibility = Visibility.Visible;
            ErrorText.Visibility = Visibility.Collapsed;

            var timer = new System.Windows.Threading.DispatcherTimer();
            timer.Interval = TimeSpan.FromSeconds(3);
            timer.Tick += (s, args) => { SuccessText.Visibility = Visibility.Collapsed; timer.Stop(); };
            timer.Start();
        }

        private void HideMessages()
        {
            ErrorText.Visibility = Visibility.Collapsed;
            SuccessText.Visibility = Visibility.Collapsed;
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
                if (child is T element && element.Name == name)
                    return element;

                var result = FindVisualChild<T>(child, name);
                if (result != null)
                    return result;
            }
            return null;
        }
    }
}