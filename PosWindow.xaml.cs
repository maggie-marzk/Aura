using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using AuraStoreManagement.ViewModels;

namespace AuraStoreManagement.Views
{
    public partial class PosWindow : Window
    {
        private PosViewModel _viewModel;

        public PosWindow(string cashierName)
        {
            InitializeComponent();
            _viewModel = new PosViewModel(cashierName);
            DataContext = _viewModel;

            Loaded += PosWindow_Loaded;
        }

        private void PosWindow_Loaded(object sender, RoutedEventArgs e)
        {
            // Bind UI elements to ViewModel commands
            SearchBox.TextChanged += (s, args) => _viewModel.SearchTerm = SearchBox.Text;

            // Products List - Add to Cart
            ProductsList.ItemContainerGenerator.StatusChanged += (s, args) =>
            {
                if (ProductsList.ItemContainerGenerator.Status == System.Windows.Controls.Primitives.GeneratorStatus.ContainersGenerated)
                {
                    foreach (var item in ProductsList.Items)
                    {
                        var container = ProductsList.ItemContainerGenerator.ContainerFromItem(item) as ContentPresenter;
                        if (container != null)
                        {
                            var btn = FindVisualChild<Button>(container, "AddToCartBtn");
                            if (btn != null)
                            {
                                btn.Click -= ProductAddClick;
                                btn.Click += ProductAddClick;
                                btn.Tag = item;
                            }
                        }
                    }
                }
            };

            // Cart List - Plus/Minus
            CartList.ItemContainerGenerator.StatusChanged += (s, args) =>
            {
                if (CartList.ItemContainerGenerator.Status == System.Windows.Controls.Primitives.GeneratorStatus.ContainersGenerated)
                {
                    foreach (var item in CartList.Items)
                    {
                        var container = CartList.ItemContainerGenerator.ContainerFromItem(item) as ContentPresenter;
                        if (container != null)
                        {
                            var minusBtn = FindVisualChild<Button>(container, "MinusBtn");
                            var plusBtn = FindVisualChild<Button>(container, "PlusBtn");

                            if (minusBtn != null)
                            {
                                minusBtn.Click -= CartMinusClick;
                                minusBtn.Click += CartMinusClick;
                                minusBtn.Tag = item;
                            }
                            if (plusBtn != null)
                            {
                                plusBtn.Click -= CartPlusClick;
                                plusBtn.Click += CartPlusClick;
                                plusBtn.Tag = item;
                            }
                        }
                    }
                }
            };

            // Action Buttons
            ClearCartBtn.Click += (s, args) => _viewModel.ClearCartCommand.Execute(null);
            CompleteSaleBtn.Click += (s, args) => _viewModel.CompleteSaleCommand.Execute(null);

            // Payment Method
            CashRadio.Checked += (s, args) => _viewModel.SelectedPaymentMethod = "Cash";
            VisaRadio.Checked += (s, args) => _viewModel.SelectedPaymentMethod = "Visa";
        }

        private void ProductAddClick(object sender, RoutedEventArgs e)
        {
            var btn = sender as Button;
            var product = btn?.Tag as Models.Product;
            if (product != null)
            {
                _viewModel.AddToCartCommand.Execute(product);
            }
        }

        private void CartMinusClick(object sender, RoutedEventArgs e)
        {
            var btn = sender as Button;
            var cartItem = btn?.Tag as CartItem;
            if (cartItem != null)
            {
                _viewModel.RemoveFromCartCommand.Execute(cartItem);
            }
        }

        private void CartPlusClick(object sender, RoutedEventArgs e)
        {
            var btn = sender as Button;
            var cartItem = btn?.Tag as CartItem;
            if (cartItem != null)
            {
                // Find original product to check stock
                var product = _viewModel.Products.FirstOrDefault(p => p.Id == cartItem.ProductId);
                if (product != null && cartItem.Quantity < product.Quantity)
                {
                    cartItem.Quantity++;
                    _viewModel.UpdateTotals(); // هذه الدالة عامة (public) الآن
                }
            }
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