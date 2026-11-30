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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace DIproject
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
      //setting all the loggers for reliability
        private readonly ILogger _logger = new MessageBoxLogger();
        private readonly IDateTimeGenerator _dateTimeGenerator = new NowDateTimeGenerator();

        public MainWindow()
        {
            InitializeComponent();
        }
            



        //standard butons and stuff:
        private void MakeButton_Click(object sender, RoutedEventArgs e)
        {
            //pop up make window
            var window = new MakeLoggerWindow(_logger, _dateTimeGenerator);
            //show the window as a dialog
            window.ShowDialog();
        }

        private void ModelButton_Click(object sender, RoutedEventArgs e)
        {
            //model window 
            var window = new ModelLoggerWindow(_logger, _dateTimeGenerator);
            window.ShowDialog();
        }

        private void YearButton_Click(object sender, RoutedEventArgs e)
        {

            //year window
            var window = new YearLoggerWindow(_logger, _dateTimeGenerator);
            window.ShowDialog();


        }
    }
}
