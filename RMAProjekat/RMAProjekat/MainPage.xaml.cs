using Microsoft.Maui.Controls;
using Plugin.Maui.Audio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;

namespace RMAProjekat
{
    public partial class MainPage : ContentPage
    {
        private List<Question> selectedQuestions;
        private int currentQuestionIndex = 0;
        private int currentRound = 1;
        private readonly int[] roundPrizes = { 100, 200, 300, 500, 1000, 2000, 4000, 8000, 16000, 32000, 64000, 125000, 250000, 500000, 1000000 };
        private bool fiftyFiftyUsed = false;
        private bool switchUsed = false;
        private bool phoneAFriendUsed = false;
        private bool askTheAudienceUsed = false;
        private bool playerWon = false;
        private bool walkedAway = false;
        private IAudioPlayer backgroundMusicPlayer;

        public MainPage()
        {
            InitializeComponent();
            InitializeApp();
        }

        private async void InitializeApp()
        {
            await DatabaseService.InitializeDatabase();
            await StartQuiz();
        }

        private async Task StartQuiz()
        {
            var questions = await DatabaseService.GetQuestionsAsync();
            selectedQuestions = new List<Question>();
            var random = new Random();

            for (int level = 1; level <= 5; level++)
            {
                var levelQuestions = questions.Where(q => q.Level == level).OrderBy(_ => random.Next()).Take(3).ToList();
                selectedQuestions.AddRange(levelQuestions);
            }

            currentQuestionIndex = 0;
            currentRound = 1;
            fiftyFiftyUsed = false;
            switchUsed = false;
            phoneAFriendUsed = false;
            askTheAudienceUsed = false;
            playerWon = false;
            RoundLabel.Text = $"Round: {currentRound}/15 (${roundPrizes[currentRound - 1]})";
            FiftyFiftyButton.Source = "fifty_icon.png";
            FiftyFiftyButton.IsEnabled = true;
            SwitchButton.Source = "switch_icon.png";
            SwitchButton.IsEnabled = true;
            PhoneAFriendButton.Source = "phone_icon.png";
            PhoneAFriendButton.IsEnabled = true;
            AskTheAudienceButton.Source = "audience_icon.png";
            AskTheAudienceButton.IsEnabled = true;
            RetryButton.IsVisible = false;
            PlayerNameEntry.IsVisible = false;
            SubmitButton.IsVisible = false;
            WalkAwayButton.IsVisible = false;
            DisplayQuestion();
            await PlayBackgroundMusicAsync();
        }

        private async void DisplayQuestion()
        {
            Option1.BackgroundColor = Option2.BackgroundColor = Option3.BackgroundColor = Option4.BackgroundColor = Color.FromArgb("#00008B");
            var questionData = selectedQuestions[currentQuestionIndex];
            QuestionLabel.Text = questionData.Text;
            Option1.Text = $"A. {questionData.Option1}";
            Option2.Text = $"B. {questionData.Option2}";
            Option3.Text = $"C. {questionData.Option3}";
            Option4.Text = $"D. {questionData.Option4}";
            Option1.IsEnabled = Option2.IsEnabled = Option3.IsEnabled = Option4.IsEnabled = true;
            if (currentRound != 1)
            {
                WalkAwayButton.IsVisible = true;
            }

            await PlayBackgroundMusicAsync();
        }

        private async void OptionClicked(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            int selectedIndex = int.Parse(button.CommandParameter.ToString());
            var correctAnswerIndex = selectedQuestions[currentQuestionIndex].CorrectAnswerIndex;

            button.BackgroundColor = Colors.Gold;

            await PlaySoundAsync("RMAProjekat.Resources.Raw.suspense.mp3");

            var correctButton = new List<Button> { Option1, Option2, Option3, Option4 }[correctAnswerIndex];
            correctButton.BackgroundColor = Colors.Green;

            if (selectedIndex == correctAnswerIndex)
            {
                await PlaySoundAsync("RMAProjekat.Resources.Raw.correct.mp3");

                if (currentRound < 15)
                {
                    currentRound++;
                    RoundLabel.Text = $"Round: {currentRound}/15 (${roundPrizes[currentRound - 1]})";
                    currentQuestionIndex++;
                    DisplayQuestion();
                }
                else
                {
                    DisplayAlert("Congratulations!", "You just won $1 million!\nYou can also enter your name and submit it to the leaderboard!", "Restart");
                    playerWon = true;
                    ShowNameEntry();
                    await PlaySoundAsync("RMAProjekat.Resources.Raw.win.mp3");
                    backgroundMusicPlayer?.Stop();
                }
            }
            else
            {
                await PlaySoundAsync("RMAProjekat.Resources.Raw.wrong.mp3");

                if (currentRound <= 5)
                {
                    // no money
                    DisplayAlert("Wrong!", "You lost! Better luck next time!\nClick the retry button on the bottom of the page to retry.\nYou can also enter your name and submit it to the leaderboard!", "Retry");
                }
                else if(currentRound <= 10)
                {
                    // leave with $1000
                    DisplayAlert("Wrong!", "You lost! But you leave with $1000. Well done!\nClick the retry button on the bottom of the page to retry.\nYou can also enter your name and submit it to the leaderboard!", "Retry");
                }
                else
                {
                    // leave with $32000
                    DisplayAlert("Wrong!", "You lost! But you leave with $32000. Great job!\nClick the retry button on the bottom of the page to retry.\nYou can also enter your name and submit it to the leaderboard!", "Retry");
                }
                ShowNameEntry();
            }
        }

        private async Task PlaySoundAsync(string resourceName)
        {
            var assembly = Assembly.GetExecutingAssembly();
            var stream = assembly.GetManifestResourceStream(resourceName);

            if (stream != null)
            {
                backgroundMusicPlayer?.Pause();

                var player = Plugin.Maui.Audio.AudioManager.Current.CreatePlayer(stream);
                player.Volume = 1.0;
                if (resourceName == "RMAProjekat.Resources.Raw.correct.mp3") player.Volume = 0.6;
                player.Play();
                await Task.Delay((int)player.Duration * 1000);

                backgroundMusicPlayer?.Play();
            }
        }

        private async Task PlayBackgroundMusicAsync()
        {
            string resourceName = currentRound switch
            {
                <= 5 => "RMAProjekat.Resources.Raw.theme1.mp3",
                <= 10 => "RMAProjekat.Resources.Raw.theme2.mp3",
                <= 14 => "RMAProjekat.Resources.Raw.theme3.mp3",
                15 => "RMAProjekat.Resources.Raw.theme4.mp3",
                _ => "RMAProjekat.Resources.Raw.theme1.mp3"
            };

            var assembly = Assembly.GetExecutingAssembly();
            var stream = assembly.GetManifestResourceStream(resourceName);

            if (stream != null)
            {
                backgroundMusicPlayer?.Stop();
                backgroundMusicPlayer = Plugin.Maui.Audio.AudioManager.Current.CreatePlayer(stream);
                backgroundMusicPlayer.Volume = 0.75;
                backgroundMusicPlayer.Loop = true;
                backgroundMusicPlayer.Play();
            }
        }

        private void FiftyFiftyClicked(object sender, EventArgs e)
        {
            if (fiftyFiftyUsed)
            {
                DisplayAlert("Lifeline Used", "You have already used your 50:50 lifeline.", "OK");
                return;
            }

            if (sender is ImageButton button)
            {
                button.Source = "fifty_icon_used.png";
            }

            fiftyFiftyUsed = true;

            var correctAnswerIndex = selectedQuestions[currentQuestionIndex].CorrectAnswerIndex;
            var incorrectOptions = new List<Button> { Option1, Option2, Option3, Option4 }
                .Where((btn, index) => index != correctAnswerIndex)
                .OrderBy(_ => Guid.NewGuid())
                .Take(2)
                .ToList();

            foreach (var btn in incorrectOptions)
            {
                btn.IsEnabled = false;
            }
        }

        private async void SwitchClicked(object sender, EventArgs e)
        {
            if (switchUsed)
            {
                DisplayAlert("Lifeline Used", "You have already used your Switch Question lifeline.", "OK");
                return;
            }

            if (sender is ImageButton button)
            {
                button.Source = "switch_icon_used.png";
            }

            switchUsed = true;

            var allQuestions = await DatabaseService.GetQuestionsAsync();
            var remainingQuestions = allQuestions.Except(selectedQuestions).Where(q => q.Level == selectedQuestions[currentQuestionIndex].Level).OrderBy(_ => Guid.NewGuid()).ToList();
            selectedQuestions[currentQuestionIndex] = remainingQuestions.First();
            DisplayQuestion();
        }

        private void PhoneAFriendClicked(object sender, EventArgs e)
        {
            if (phoneAFriendUsed)
            {
                DisplayAlert("Lifeline Used", "You have already used your Phone a Friend lifeline.", "OK");
                return;
            }

            if (sender is ImageButton button)
            {
                button.Source = "phone_icon_used.png";
            }

            phoneAFriendUsed = true;
            
            var questionData = selectedQuestions[currentQuestionIndex];
            var correctAnswerIndex = selectedQuestions[currentQuestionIndex].CorrectAnswerIndex;
            var random = new Random();
            bool giveCorrectAnswer = random.Next(100) < 70;     // 70% chance of giving correct answer
            string[] Options = [questionData.Option1, questionData.Option2, questionData.Option3, questionData.Option4];

            string suggestedAnswer = giveCorrectAnswer
                ? Options[correctAnswerIndex]
                : Options
                    .Where((_, index) => index != correctAnswerIndex)
                    .OrderBy(_ => Guid.NewGuid())
                    .First();
            
            DisplayAlert("Phone a Friend", $"Your friend suggests that the answer might be '{suggestedAnswer}'.", "OK");
        }

        private void AskTheAudienceClicked(object sender, EventArgs e)
        {
            if (askTheAudienceUsed)
            {
                DisplayAlert("Lifeline Used", "You have already used your Ask the Audience lifeline.", "OK");
                return;
            }

            if (sender is ImageButton button)
            {
                button.Source = "audience_icon_used.png";
            }

            askTheAudienceUsed = true;

            var correctAnswerIndex = selectedQuestions[currentQuestionIndex].CorrectAnswerIndex;
            var audienceVotes = new double[4];
            Random random = new();

            audienceVotes[correctAnswerIndex] = currentRound switch
            {
                (< 6) => random.NextDouble() * (70 - 40) + 40,      // 40-70%
                (< 11) => random.NextDouble() * (50 - 30) + 30,     // 30-50%
                (< 15) => random.NextDouble() * (40 - 20) + 20,     // 20-40%
                15 => random.NextDouble() * (25 - 10) + 10          // 10-25%
            }; 
            double remainingPercentage = 100.0 - audienceVotes[correctAnswerIndex];

            var incorrectIndexes = Enumerable.Range(0, 4).Where(i => i != correctAnswerIndex).ToList();
            foreach (var index in incorrectIndexes)
            {
                audienceVotes[index] = random.NextDouble() * remainingPercentage / incorrectIndexes.Count;
                remainingPercentage -= audienceVotes[index];
            }

            double currentSum = audienceVotes.Sum();
            if (Math.Abs(currentSum - 100.0) >= 0.01)
            {
                audienceVotes[correctAnswerIndex] += 100.0 - currentSum;
            }

            var audienceResult = string.Join("\n", audienceVotes.Select((vote, index) => $"Option {index + 1}: {vote:0.00}%"));
            DisplayAlert("Ask the Audience", audienceResult, "OK");
        }

        private void ShowNameEntry()
        {
            WalkAwayButton.IsVisible = false;
            PlayerNameEntry.IsVisible = true;
            SubmitButton.IsVisible = true;
            RetryButton.IsVisible = true;
            Option1.IsEnabled = Option2.IsEnabled = Option3.IsEnabled = Option4.IsEnabled = false;
            FiftyFiftyButton.IsEnabled = false;
            SwitchButton.IsEnabled = false;
            PhoneAFriendButton.IsEnabled = false;
            AskTheAudienceButton.IsEnabled = false;

            backgroundMusicPlayer?.Stop();
        }

        private async void SubmitButtonClicked(object sender, EventArgs e)
        {
            var playerName = PlayerNameEntry.Text;
            int prizeAmount;
            if(walkedAway)
            {
                prizeAmount = roundPrizes[currentRound - 2];
            }
            else
            {
                prizeAmount = currentRound switch
                {
                    (< 6) => 0,
                    (< 11) => 1000,
                    (< 15) => 32000,
                    15 => playerWon ? 1000000 : 32000
                };
            }

            if (!string.IsNullOrEmpty(playerName))
            {
                var player = new Player { Name = playerName, Prize = prizeAmount, Round = currentRound};
                await DatabaseService.SavePlayerAsync(player);
                DisplayAlert("Success", "Your score has been saved!", "OK");
                PlayerNameEntry.IsVisible = false;
                SubmitButton.IsVisible = false;
            }
            else
            {
                DisplayAlert("Error", "Please enter your name.", "OK");
            }
        }

        private void RetryClicked(object sender, EventArgs e)
        {
            StartQuiz();
        }

        private void GoToRulesPage(object sender, EventArgs e)
        {
            backgroundMusicPlayer?.Stop();
            Navigation.PushModalAsync(new RulesPage());
        }

        private void GoToHistoryPage(object sender, EventArgs e)
        {
            backgroundMusicPlayer?.Stop();
            Navigation.PushModalAsync(new HistoryPage());
        }

        private void GoToLeaderboardPage(object sender, EventArgs e)
        {
            backgroundMusicPlayer?.Stop();
            Navigation.PushModalAsync(new LeaderboardPage());
        }

        private async void WalkAwayClicked(object sender, EventArgs e)
        {
            WalkAwayButton.IsVisible = false;
            walkedAway = true;
            var correctAnswerIndex = selectedQuestions[currentQuestionIndex].CorrectAnswerIndex;
            var correctButton = new List<Button> { Option1, Option2, Option3, Option4 }[correctAnswerIndex];
            correctButton.BackgroundColor = Colors.Green;
            DisplayAlert("Walk Away", $"You have walked away, securing yourself ${roundPrizes[currentRound - 2]}.\nClick the retry button on the bottom of the page to retry.\nYou can also enter your name and submit it to the leaderboard!", "OK");
            await PlaySoundAsync("RMAProjekat.Resources.Raw.winWalkAway.mp3");
            ShowNameEntry();
        }
    }
}