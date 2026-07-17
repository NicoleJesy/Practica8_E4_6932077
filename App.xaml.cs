using Microsoft.Extensions.DependencyInjection;

namespace EJERCICIO4
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
            MainPage = new EjemploGrid();
        }
    }
}