using Avalonia.Controls;
using Avalonia.Interactivity;
using Lopushokk.Models;
using Lopushokk.ViewModels;
using Lopushokk.Views;
using System.Linq;

namespace Lopushokk
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            var vm = new ProductListViewModel();
            DataContext = vm;

            vm.OnRequestEdit += (editVm) =>
            {
                var win = new Lopushokk.Views.EditProductWindow(editVm);
                win.ShowDialog(this);
                win.Closed += (s, e) => vm.Refresh();
            };

            var lb = this.FindControl<ListBox>("ProductListBox");
            if (lb != null)
            {
                lb.SelectionChanged += (s, e) =>
                {
                    vm.SelectedProducts.Clear();
                    foreach (var item in lb.SelectedItems)
                    {
                        if (item is Product p) vm.SelectedProducts.Add(p);
                    }
                };
            }
        }

        private async void ChangeCost_Click(object? sender, RoutedEventArgs e)
        {
            if (DataContext is ProductListViewModel vm && vm.SelectedProducts.Count > 0)
            {
                var avg = vm.SelectedProducts.Average(p => p.MinCostForAgent);
                var win = new ChangeCostWindow(avg);
                await win.ShowDialog(this);
                if (win.IsConfirmed)
                {
                    vm.ChangeCost(win.Result);
                }
            }
        }
    }
}