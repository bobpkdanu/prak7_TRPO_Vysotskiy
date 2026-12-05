using prak7_TRPO_Vysotskiy.Models;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace prak7_TRPO_Vysotskiy
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            Product product = new Product();

            DataContext = product;
        }

        private void OpenVariant_Click(object sender, RoutedEventArgs e)
        {
            Electric window = new Electric();
            window.ShowDialog();
        }
    }
}