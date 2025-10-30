namespace RMAProjekat;

public partial class HistoryPage : ContentPage
{
	public HistoryPage()
	{
		InitializeComponent();
	}

    private void GoToMainPage(object sender, EventArgs e)
    {
        Navigation.PushModalAsync(new MainPage());
    }

    private void GoToRulesPage(object sender, EventArgs e)
    {
        Navigation.PushModalAsync(new RulesPage());
    }

    private void GoToLeaderboardPage(object sender, EventArgs e)
    {
        Navigation.PushModalAsync(new LeaderboardPage());
    }
}