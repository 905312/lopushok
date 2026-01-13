using Avalonia.Controls;
using Avalonia.Interactivity;

namespace Lopushokk.Views
{
    public partial class ChangeCostWindow : Window
    {
        public decimal Result { get; private set; }
        public bool IsConfirmed { get; private set; }

        public ChangeCostWindow(decimal defaultValue)
        {
            InitializeComponent();
            var input = this.FindControl<TextBox>("CostInput");
            if (input != null) input.Text = defaultValue.ToString("F2");
        }

        private void Change_Click(object? sender, RoutedEventArgs e)
        {
            var input = this.FindControl<TextBox>("CostInput");
            if (decimal.TryParse(input?.Text, out decimal val))
            {
                Result = val;
                IsConfirmed = true;
                Close();
            }
        }

        private void Cancel_Click(object? sender, RoutedEventArgs e) => Close();
    }
}
