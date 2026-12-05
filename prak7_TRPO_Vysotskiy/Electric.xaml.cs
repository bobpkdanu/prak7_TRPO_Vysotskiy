using prak7_TRPO_Vysotskiy.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace prak7_TRPO_Vysotskiy
{
    /// <summary>
    /// Логика взаимодействия для Electric.xaml
    /// </summary>
    public partial class Electric : Window
    {
        public Electric()
        {
            InitializeComponent();

            ElectricityUsage usage = new ElectricityUsage();
            DataContext = usage;


        }
    }
}
