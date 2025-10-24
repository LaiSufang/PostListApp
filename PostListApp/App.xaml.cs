using PostListApp.Pages;

namespace PostListApp
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            MainPage = new NewsHomePage();
        }
    }
}
