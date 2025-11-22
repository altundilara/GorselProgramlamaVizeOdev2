using Microsoft.Extensions.DependencyInjection;

namespace GorselProgramlamaVizeOdev2
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
            MainPage = new AppShell();
        }
    }
}