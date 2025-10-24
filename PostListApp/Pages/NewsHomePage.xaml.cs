using PostListApp.Models;
using PostListApp.Services;
using System.Threading.Tasks;

namespace PostListApp.Pages;

public partial class NewsHomePage : ContentPage
{
    public List<Root> NewsList;

    public NewsHomePage()
    {
        InitializeComponent();
        NewsList = new List<Root>();
        // bind the list to the CollectionView
        CvNews.ItemsSource = NewsList;

        GetBreakingNews();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await GetBreakingNews();
    }

    private async Task GetBreakingNews()
    {
        var apiService = new ApiService();
        var newsResult = await apiService.GetNews();
        
        CvNews.ItemsSource = newsResult;
    }
}