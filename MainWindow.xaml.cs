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

namespace Penzvalto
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

        private double osszesen = 0;

		private void Torles_Click(object sender, RoutedEventArgs e)
		{
			Forintmezo.Text = "0";
			atvaltottValuta.Text = "0";
			visszafele.IsChecked = false;
			Valutamezo.SelectedIndex = -1;
			osszesen = 0;
		}

		private void Atvaltas_Click(object sender, RoutedEventArgs e)
		{
            if (Valutamezo.SelectedItem is ComboBoxItem item)
            {
				var HUF = double.Parse(item.Tag.ToString() ?? "0");

				if (double.TryParse(Forintmezo.Text, out double forint) && forint > 0)
				{
					double sorOsszeg = forint / HUF;

					osszesen = Math.Round(sorOsszeg, 2);
					atvaltottValuta.Text = osszesen.ToString();

				}
				if (visszafele.IsChecked==true)
				{
					double sorOsszeg = forint * HUF;

					osszesen = Math.Round(sorOsszeg, 2);
					atvaltottValuta.Text = osszesen.ToString();
				}
				
			}
		}

		private void Forintmezo_TextChanged(object sender, TextChangedEventArgs e)
		{

		}
	}     
}