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
    /// Interaction logic for MakeLoggerWindow.xaml
    /// </summary>
    public partial class MakeLoggerWindow : Window
    {
            private readonly ILogger _logger;
            private readonly IDateTimeGenerator _dateTimeGenerator;

            public MakeLoggerWindow(ILogger logger, IDateTimeGenerator dateTimeGenerator)
            {
                InitializeComponent();
                _logger = logger; //logger function to work (importatnt)
            _dateTimeGenerator = dateTimeGenerator;
            }

            private void SubaruButton_Click(object sender, RoutedEventArgs e)
            {
                _logger.LogMessage("Make button Subaru was pressed", _dateTimeGenerator);
            }

            private void ChevyButton_Click(object sender, RoutedEventArgs e)
            {
                _logger.LogMessage("Make button Chevy was pressed", _dateTimeGenerator);
            }

            private void HondaButton_Click(object sender, RoutedEventArgs e)
            {
                _logger.LogMessage("Make button Honda was pressed", _dateTimeGenerator);
            }
        }
    }

