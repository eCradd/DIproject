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
    /// Interaction logic for YearLoggerWindow.xaml
    /// </summary>
    public partial class YearLoggerWindow : Window
    {
        private readonly ILogger _logger;
        private readonly IDateTimeGenerator _dateTimeGenerator;

        public YearLoggerWindow(ILogger logger, IDateTimeGenerator dateTimeGenerator)
        {
            InitializeComponent();
            _logger = logger;
            _dateTimeGenerator = dateTimeGenerator;
        }

        private void Button2024_Click(object sender, RoutedEventArgs e)
        {
            _logger.LogMessage("Year button 2024 was pressed", _dateTimeGenerator);
        }

        private void Button2025_Click(object sender, RoutedEventArgs e)
        {
            _logger.LogMessage("Year button 2025 was pressed", _dateTimeGenerator);
        }

        private void Button2026_Click(object sender, RoutedEventArgs e)
        {
            _logger.LogMessage("Year button 2026 was pressed", _dateTimeGenerator);
        }
    }
}
