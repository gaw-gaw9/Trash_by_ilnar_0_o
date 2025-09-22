using System.Threading.Tasks;
using Avalonia.Controls;
using AvoloniaSecondProject1.Data;
using AvoloniaSecondProject1.Models;
using AvoloniaSecondProject1.ViewModels;

namespace AvoloniaSecondProject1.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            a_menya_bili_v_detstve.Content = new Users();
        }

        private async void Button_click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {

        }
        private async void Button_click2(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {

        }
        private async void Button_click3(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {

        }

    }
}