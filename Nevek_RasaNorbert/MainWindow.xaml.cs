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

namespace Nevek_RasaNorbert
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        

       
       

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            string[] nevek = txt_box.Text.Split(',');
    
            foreach (var n in nevek)
            {
                listb_nevek.Items.Add(n);
            }
                
            

            
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            

        }
    }
}
