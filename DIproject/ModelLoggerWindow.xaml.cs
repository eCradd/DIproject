using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace DIproject
{
    /// <summary>
    /// Interaction logic for ModelLoggerWindow.xaml
    /// </summary>
    public partial class ModelLoggerWindow : Window
    {
        private readonly ILogger _logger;
        private readonly IDateTimeGenerator _dateTimeGenerator;

        public ModelLoggerWindow(ILogger logger, IDateTimeGenerator dateTimeGenerator)
        {
            InitializeComponent();
            _logger = logger;
            _dateTimeGenerator = dateTimeGenerator;
        }

        private void CoupeButton_Click(object sender, RoutedEventArgs e)
        {
            _logger.LogMessage("Model button Coupe was pressed", _dateTimeGenerator);
        }

        private void TruckButton_Click(object sender, RoutedEventArgs e)
        {
            _logger.LogMessage("Model button Truck was pressed", _dateTimeGenerator);
        }

        private void SedanButton_Click(object sender, RoutedEventArgs e)
        {
            _logger.LogMessage("Model button Sedan was pressed", _dateTimeGenerator);
        }
    }
}
