using System;
using System.Windows;

namespace WpfApp1
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Oblicz_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                double dystans = double.Parse(Dystans.Text);
                double spalanie = double.Parse(Spalanie.Text);

                double cenaPaliwa = 0;

                if (Benzyna.IsChecked == true)
                    cenaPaliwa = 5.73;
                else if (Olej.IsChecked == true)
                    cenaPaliwa = 6.03;
                else if (Gaz.IsChecked == true)
                    cenaPaliwa = 2.56;
                else
                {
                    MessageBox.Show("Wybierz rodzaj paliwa.", "Błąd", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                double zuzycie = (dystans * spalanie) / 100;
                double koszt = zuzycie * cenaPaliwa;

                Spalanie_calk.Text = $"Koszt przejazdu: {koszt:F2} zł";
            }
            catch (FormatException)
            {
                MessageBox.Show("Wprowadź poprawne liczby w polach Dystans i Spalanie.", "Błąd", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
