using System.Windows;

namespace WPF
{
    /// <summary>Start screen: open the Read or Write window.</summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void ReadButton_Click(object sender, RoutedEventArgs e)
        {
            new ReadWindow().Show();
        }

        private void WriteButton_Click(object sender, RoutedEventArgs e)
        {
            new WriteWindow().Show();
        }
    }
}
