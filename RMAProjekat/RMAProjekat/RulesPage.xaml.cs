namespace RMAProjekat;

public partial class RulesPage : ContentPage
{
	public RulesPage()
	{
		InitializeComponent();
    }

    private void GoToMainPage(object sender, EventArgs e)
    {
        Navigation.PushModalAsync(new MainPage());
    }

    private void GoToHistoryPage(object sender, EventArgs e)
    {
        Navigation.PushModalAsync(new HistoryPage());
    }

    private void GoToLeaderboardPage(object sender, EventArgs e)
    {
        Navigation.PushModalAsync(new LeaderboardPage());
    }
}