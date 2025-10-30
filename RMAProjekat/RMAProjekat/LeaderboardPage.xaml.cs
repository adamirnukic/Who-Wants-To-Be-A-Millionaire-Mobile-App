namespace RMAProjekat;

public partial class LeaderboardPage : ContentPage
{
	public LeaderboardPage()
	{
		InitializeComponent();
        LoadLeaderboard();
    }

    private async Task LoadLeaderboard()
    {
        var players = await DatabaseService.GetPlayersAsync();
        LeaderboardListView.ItemsSource = players;
    }

    private void GoToMainPage(object sender, EventArgs e)
    {
        Navigation.PushModalAsync(new MainPage());
    }

    private void GoToRulesPage(object sender, EventArgs e)
    {
        Navigation.PushModalAsync(new RulesPage());
    }

    private void GoToHistoryPage(object sender, EventArgs e)
    {
        Navigation.PushModalAsync(new HistoryPage());
    }
}