using Avalonia.Controls;
using Avalonia.Interactivity;
using Lopushokk.ViewModels;

namespace Lopushokk.Views
{
    public partial class EditProductWindow : Window
    {
        public EditProductWindow()
        {
            InitializeComponent();
        }

        public EditProductWindow(EditProductViewModel viewModel) : this()
        {
            DataContext = viewModel;
            viewModel.RequestClose += Close;
        }

        private void Cancel_Click(object? sender, RoutedEventArgs e) => Close();
    }
}
