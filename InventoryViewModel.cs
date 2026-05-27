using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using AuraStoreManagement.Models;

namespace AuraStoreManagement.ViewModels
{
    public class InventoryViewModel : BaseViewModel
    {
        private ObservableCollection<Product> _products;
        private string _searchTerm;
        private Product _selectedProduct;
        private bool _isEditing;
        private string _errorMessage;
        private string _successMessage;

        // Form properties
        private int _editId;
        private string _editName;
        private string _editSku;
        private decimal _editPrice;
        private int _editQuantity;
        private int _editLowStockThreshold;
        private string _editBarcode;
        private string _editImageUrl;

        public InventoryViewModel()
        {
            _products = new ObservableCollection<Product>();

            LoadProductsCommand = new RelayCommand(_ => LoadProducts());
            SaveProductCommand = new RelayCommand(SaveProduct, CanSaveProduct);
            DeleteProductCommand = new RelayCommand(DeleteProduct, CanDeleteProduct);
            EditProductCommand = new RelayCommand(EditProduct);
            CancelEditCommand = new RelayCommand(_ => CancelEdit());
            AddNewCommand = new RelayCommand(_ => AddNew());

            LoadProducts();
        }

        public ICommand LoadProductsCommand { get; }
        public ICommand SaveProductCommand { get; }
        public ICommand DeleteProductCommand { get; }
        public ICommand EditProductCommand { get; }
        public ICommand CancelEditCommand { get; }
        public ICommand AddNewCommand { get; }

        public ObservableCollection<Product> Products
        {
            get => _products;
            set => SetProperty(ref _products, value);
        }

        public string SearchTerm
        {
            get => _searchTerm;
            set
            {
                if (SetProperty(ref _searchTerm, value))
                    LoadProducts();
            }
        }

        public Product SelectedProduct
        {
            get => _selectedProduct;
            set
            {
                SetProperty(ref _selectedProduct, value);
                if (value != null && !IsEditing)
                {
                    LoadProductToEdit(value);
                }
            }
        }

        public bool IsEditing
        {
            get => _isEditing;
            set => SetProperty(ref _isEditing, value);
        }

        public string ErrorMessage
        {
            get => _errorMessage;
            set => SetProperty(ref _errorMessage, value);
        }

        public string SuccessMessage
        {
            get => _successMessage;
            set => SetProperty(ref _successMessage, value);
        }

        // Edit Properties
        public int EditId
        {
            get => _editId;
            set => SetProperty(ref _editId, value);
        }

        public string EditName
        {
            get => _editName;
            set => SetProperty(ref _editName, value);
        }

        public string EditSku
        {
            get => _editSku;
            set => SetProperty(ref _editSku, value);
        }

        public decimal EditPrice
        {
            get => _editPrice;
            set => SetProperty(ref _editPrice, value);
        }

        public int EditQuantity
        {
            get => _editQuantity;
            set => SetProperty(ref _editQuantity, value);
        }

        public int EditLowStockThreshold
        {
            get => _editLowStockThreshold;
            set => SetProperty(ref _editLowStockThreshold, value);
        }

        public string EditBarcode
        {
            get => _editBarcode;
            set => SetProperty(ref _editBarcode, value);
        }

        public string EditImageUrl
        {
            get => _editImageUrl;
            set => SetProperty(ref _editImageUrl, value);
        }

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

        private void LoadProductToEdit(Product product)
        {
            if (product == null) return;

            EditId = product.Id;
            EditName = product.Name;
            EditSku = product.SKU;
            EditPrice = product.Price;
            EditQuantity = product.Quantity;
            EditLowStockThreshold = product.LowStockThreshold;
            EditBarcode = product.Barcode;
            EditImageUrl = product.ImageUrl;
            IsEditing = true;
            ErrorMessage = "";
            SuccessMessage = "";
        }

        private bool CanSaveProduct(object param)
        {
            return !string.IsNullOrWhiteSpace(EditName) &&
                   !string.IsNullOrWhiteSpace(EditSku) &&
                   EditPrice >= 0 &&
                   EditQuantity >= 0 &&
                   EditLowStockThreshold >= 0;
        }

        private void SaveProduct(object param)
        {
            ErrorMessage = "";
            SuccessMessage = "";

            try
            {
                using (var context = new AppDbContext())
                {
                    if (EditId > 0 && IsEditing)
                    {
                        // Update existing product
                        var product = context.Products.Find(EditId);
                        if (product != null)
                        {
                            product.Name = EditName;
                            product.SKU = EditSku;
                            product.Price = EditPrice;
                            product.Quantity = EditQuantity;
                            product.LowStockThreshold = EditLowStockThreshold;
                            product.Barcode = EditBarcode;
                            product.ImageUrl = EditImageUrl;

                            context.SaveChanges();
                            SuccessMessage = "Product updated successfully!";
                        }
                    }
                    else
                    {
                        // Check if SKU exists
                        var existing = context.Products.FirstOrDefault(p => p.SKU == EditSku);
                        if (existing != null)
                        {
                            ErrorMessage = "SKU already exists!";
                            return;
                        }

                        // Create new product
                        var newProduct = new Product
                        {
                            Name = EditName,
                            SKU = EditSku,
                            Price = EditPrice,
                            Quantity = EditQuantity,
                            LowStockThreshold = EditLowStockThreshold,
                            Barcode = EditBarcode,
                            ImageUrl = EditImageUrl
                        };

                        context.Products.Add(newProduct);
                        context.SaveChanges();
                        SuccessMessage = "Product added successfully!";
                    }
                }

                CancelEdit();
                LoadProducts();

                // Clear success message after 3 seconds
                System.Windows.Threading.Dispatcher.CurrentDispatcher.InvokeAsync(() =>
                {
                    System.Threading.Tasks.Task.Delay(3000).ContinueWith(t =>
                    {
                        System.Windows.Threading.Dispatcher.CurrentDispatcher.Invoke(() =>
                        {
                            SuccessMessage = "";
                        });
                    });
                });
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Error saving product: {ex.Message}";
            }
        }

        private bool CanDeleteProduct(object param)
        {
            return SelectedProduct != null;
        }

        private void DeleteProduct(object param)
        {
            var result = System.Windows.MessageBox.Show($"Delete {SelectedProduct.Name}?", "Confirm Delete",
                System.Windows.MessageBoxButton.YesNo, System.Windows.MessageBoxImage.Warning);

            if (result == System.Windows.MessageBoxResult.Yes)
            {
                try
                {
                    using (var context = new AppDbContext())
                    {
                        var productToDelete = context.Products.Find(SelectedProduct.Id);
                        if (productToDelete != null)
                        {
                            context.Products.Remove(productToDelete);
                            context.SaveChanges();
                        }
                    }

                    CancelEdit();
                    LoadProducts();

                    SuccessMessage = "Product deleted successfully!";
                    System.Windows.Threading.Dispatcher.CurrentDispatcher.InvokeAsync(() =>
                    {
                        System.Threading.Tasks.Task.Delay(3000).ContinueWith(t =>
                        {
                            System.Windows.Threading.Dispatcher.CurrentDispatcher.Invoke(() =>
                            {
                                SuccessMessage = "";
                            });
                        });
                    });
                }
                catch (Exception ex)
                {
                    ErrorMessage = $"Error deleting product: {ex.Message}";
                }
            }
        }

        private void EditProduct(object param)
        {
            var product = param as Product;
            if (product != null)
            {
                SelectedProduct = product;
                LoadProductToEdit(product);
            }
        }

        private void CancelEdit()
        {
            SelectedProduct = null;
            IsEditing = false;
            EditId = 0;
            EditName = "";
            EditSku = "";
            EditPrice = 0;
            EditQuantity = 0;
            EditLowStockThreshold = 5;
            EditBarcode = "";
            EditImageUrl = "";
            ErrorMessage = "";
            SuccessMessage = "";
        }

        private void AddNew()
        {
            CancelEdit();
            IsEditing = true;
            EditId = 0;
        }
    }
}