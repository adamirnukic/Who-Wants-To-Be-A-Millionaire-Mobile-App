using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SQLite;
using System.IO;

namespace RMAProjekat
{
    public static class DatabaseService
    {
        private static SQLiteAsyncConnection _database;

        public static async Task InitializeDatabase()
        {
            if (_database != null)
                return;

            var databasePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "players.db");

            _database = new SQLiteAsyncConnection(databasePath);
            await _database.CreateTableAsync<Player>();
            await _database.CreateTableAsync<Question>();

            Console.WriteLine($"Database path: {databasePath}");

            var playerCount = await _database.Table<Player>().CountAsync();
            if (playerCount == 0)
            {
                await DatabaseService.SavePlayerAsync(new Player { Name = "Abida", Prize = 1000000, Round = 15 });
                await DatabaseService.SavePlayerAsync(new Player { Name = "Esada", Prize = 125000, Round = 13 });
                await DatabaseService.SavePlayerAsync(new Player { Name = "Lamija", Prize = 32000, Round = 15 });
                await DatabaseService.SavePlayerAsync(new Player { Name = "Merjem", Prize = 32000, Round = 11 });
                await DatabaseService.SavePlayerAsync(new Player { Name = "Aldina", Prize = 16000, Round = 10 });
                await DatabaseService.SavePlayerAsync(new Player { Name = "Adamir", Prize = 0, Round = 1 });
            }

            var questionCount = await _database.Table<Question>().CountAsync();
            if (questionCount == 0)
            {
                await DatabaseService.SaveQuestionAsync(new Question { Text = "What is the capital of France?", Option1 = "Rome", Option2 = "London", Option3 = "Berlin", Option4 = "Paris", CorrectAnswerIndex = 3, Level = 1 });
                await DatabaseService.SaveQuestionAsync(new Question { Text = "What is the currency of the United States?", Option1 = "Euro", Option2 = "Dollar", Option3 = "Pound", Option4 = "Yen", CorrectAnswerIndex = 1, Level = 1 });
                await DatabaseService.SaveQuestionAsync(new Question { Text = "Which planet is closest to the Sun?", Option1 = "Venus", Option2 = "Mercury", Option3 = "Mars", Option4 = "Earth", CorrectAnswerIndex = 1, Level = 1 });
                await DatabaseService.SaveQuestionAsync(new Question { Text = "How many colors are there in a rainbow?", Option1 = "5", Option2 = "7", Option3 = "6", Option4 = "8", CorrectAnswerIndex = 1, Level = 1 });
                await DatabaseService.SaveQuestionAsync(new Question { Text = "What is the largest organ in the human body?", Option1 = "Heart", Option2 = "Liver", Option3 = "Skin", Option4 = "Brain", CorrectAnswerIndex = 2, Level = 1 });
                await DatabaseService.SaveQuestionAsync(new Question { Text = "What is the capital of Canada?", Option1 = "Toronto", Option2 = "Ottawa", Option3 = "Montreal", Option4 = "Vancouver", CorrectAnswerIndex = 1, Level = 1 });
                await DatabaseService.SaveQuestionAsync(new Question { Text = "What is the smallest planet in our solar system?", Option1 = "Mercury", Option2 = "Venus", Option3 = "Mars", Option4 = "Pluto", CorrectAnswerIndex = 0, Level = 1 });
                await DatabaseService.SaveQuestionAsync(new Question { Text = "What is the largest mammal?", Option1 = "Elephant", Option2 = "Blue Whale", Option3 = "Shark", Option4 = "Giraffe", CorrectAnswerIndex = 1, Level = 1 });
                await DatabaseService.SaveQuestionAsync(new Question { Text = "What is the fastest land animal?", Option1 = "Lion", Option2 = "Elephant", Option3 = "Cheetah", Option4 = "Horse", CorrectAnswerIndex = 2, Level = 1 });
                await DatabaseService.SaveQuestionAsync(new Question { Text = "Which vitamin is produced by the body when exposed to sunlight?", Option1 = "Vitamin A", Option2 = "Vitamin B", Option3 = "Vitamin C", Option4 = "Vitamin D", CorrectAnswerIndex = 3, Level = 1 });

                await DatabaseService.SaveQuestionAsync(new Question { Text = "Which is the largest ocean?", Option1 = "Indian", Option2 = "Pacific", Option3 = "Atlantic", Option4 = "Arctic", CorrectAnswerIndex = 1, Level = 2 });
                await DatabaseService.SaveQuestionAsync(new Question { Text = "What is the boiling point of water?", Option1 = "90°C", Option2 = "100°C", Option3 = "110°C", Option4 = "120°C", CorrectAnswerIndex = 1, Level = 2 });
                await DatabaseService.SaveQuestionAsync(new Question { Text = "Which planet is known as the Red Planet?", Option1 = "Mars", Option2 = "Earth", Option3 = "Saturn", Option4 = "Jupiter", CorrectAnswerIndex = 0, Level = 2 });
                await DatabaseService.SaveQuestionAsync(new Question { Text = "What is the freezing point of water?", Option1 = "0°C", Option2 = "-10°C", Option3 = "5°C", Option4 = "-5°C", CorrectAnswerIndex = 0, Level = 2 });
                await DatabaseService.SaveQuestionAsync(new Question { Text = "How many legs does a spider have?", Option1 = "6", Option2 = "8", Option3 = "10", Option4 = "4", CorrectAnswerIndex = 1, Level = 2 });
                await DatabaseService.SaveQuestionAsync(new Question { Text = "Which animal is known as the king of the jungle?", Option1 = "Tiger", Option2 = "Lion", Option3 = "Elephant", Option4 = "Bear", CorrectAnswerIndex = 1, Level = 2 });
                await DatabaseService.SaveQuestionAsync(new Question { Text = "What is the main ingredient in bread?", Option1 = "Sugar", Option2 = "Flour", Option3 = "Salt", Option4 = "Yeast", CorrectAnswerIndex = 1, Level = 2 });
                await DatabaseService.SaveQuestionAsync(new Question { Text = "Which continent is the largest by area?", Option1 = "Africa", Option2 = "Asia", Option3 = "Europe", Option4 = "South America", CorrectAnswerIndex = 1, Level = 2 });
                await DatabaseService.SaveQuestionAsync(new Question { Text = "How many teeth does an adult human typically have?", Option1 = "28", Option2 = "30", Option3 = "32", Option4 = "34", CorrectAnswerIndex = 2, Level = 2 });
                await DatabaseService.SaveQuestionAsync(new Question { Text = "Which planet is known as the 'Giant Red Spot'?", Option1 = "Venus", Option2 = "Jupiter", Option3 = "Saturn", Option4 = "Mars", CorrectAnswerIndex = 1, Level = 2 });

                await DatabaseService.SaveQuestionAsync(new Question { Text = "Who wrote 'Romeo and Juliet'?", Option1 = "William Shakespeare", Option2 = "Charles Dickens", Option3 = "Mark Twain", Option4 = "J.K. Rowling", CorrectAnswerIndex = 0, Level = 3 });
                await DatabaseService.SaveQuestionAsync(new Question { Text = "What is the square root of 81?", Option1 = "10", Option2 = "9", Option3 = "7", Option4 = "8", CorrectAnswerIndex = 1, Level = 3 });
                await DatabaseService.SaveQuestionAsync(new Question { Text = "Which gas do plants use during photosynthesis?", Option1 = "Hydrogen", Option2 = "Oxygen", Option3 = "Nitrogen", Option4 = "Carbon Dioxide", CorrectAnswerIndex = 3, Level = 3 });
                await DatabaseService.SaveQuestionAsync(new Question { Text = "What is the chemical symbol for water?", Option1 = "H2", Option2 = "CO2", Option3 = "O2", Option4 = "H2O", CorrectAnswerIndex = 3, Level = 3 });
                await DatabaseService.SaveQuestionAsync(new Question { Text = "What is the hardest natural substance?", Option1 = "Gold", Option2 = "Diamond", Option3 = "Iron", Option4 = "Silver", CorrectAnswerIndex = 1, Level = 3 });
                await DatabaseService.SaveQuestionAsync(new Question { Text = "What is the name of the largest desert in the world?", Option1 = "Sahara", Option2 = "Gobi", Option3 = "Antarctic Desert", Option4 = "Kalahari", CorrectAnswerIndex = 2, Level = 3 });
                await DatabaseService.SaveQuestionAsync(new Question { Text = "What is the capital of Japan?", Option1 = "Kyoto", Option2 = "Osaka", Option3 = "Tokyo", Option4 = "Kinshasa", CorrectAnswerIndex = 2, Level = 3 });
                await DatabaseService.SaveQuestionAsync(new Question { Text = "What is the speed of sound?", Option1 = "340 m/s", Option2 = "300 m/s", Option3 = "320 m/s", Option4 = "360 m/s", CorrectAnswerIndex = 0, Level = 3 });
                await DatabaseService.SaveQuestionAsync(new Question { Text = "Which metal is liquid at room temperature?", Option1 = "Gold", Option2 = "Mercury", Option3 = "Iron", Option4 = "Silver", CorrectAnswerIndex = 1, Level = 3 });
                await DatabaseService.SaveQuestionAsync(new Question { Text = "What is the study of stars and planets called?", Option1 = "Astrology", Option2 = "Astronomy", Option3 = "Geology", Option4 = "Meteorology", CorrectAnswerIndex = 1, Level = 3 });

                await DatabaseService.SaveQuestionAsync(new Question { Text = "Which country invented paper?", Option1 = "China", Option2 = "Egypt", Option3 = "India", Option4 = "Greece", CorrectAnswerIndex = 0, Level = 4 });
                await DatabaseService.SaveQuestionAsync(new Question { Text = "What is the capital of Australia?", Option1 = "Canberra", Option2 = "Melbourne", Option3 = "Sydney", Option4 = "Perth", CorrectAnswerIndex = 0, Level = 4 });
                await DatabaseService.SaveQuestionAsync(new Question { Text = "Who painted the Mona Lisa?", Option1 = "Leonardo da Vinci", Option2 = "Raphael", Option3 = "Michelangelo", Option4 = "Van Gogh", CorrectAnswerIndex = 0, Level = 4 });
                await DatabaseService.SaveQuestionAsync(new Question { Text = "How many elements are there in the periodic table?", Option1 = "128", Option2 = "118", Option3 = "108", Option4 = "138", CorrectAnswerIndex = 1, Level = 4 });
                await DatabaseService.SaveQuestionAsync(new Question { Text = "Which organ in the human body is responsible for detoxification?", Option1 = "Lungs", Option2 = "Heart", Option3 = "Liver", Option4 = "Kidneys", CorrectAnswerIndex = 2, Level = 4 });
                await DatabaseService.SaveQuestionAsync(new Question { Text = "What is the name of the longest river in the world?", Option1 = "Amazon", Option2 = "Nile", Option3 = "Yangtze", Option4 = "Mississippi", CorrectAnswerIndex = 1, Level = 4 });
                await DatabaseService.SaveQuestionAsync(new Question { Text = "What is the largest planet in our solar system?", Option1 = "Earth", Option2 = "Jupiter", Option3 = "Saturn", Option4 = "Mars", CorrectAnswerIndex = 1, Level = 4 });
                await DatabaseService.SaveQuestionAsync(new Question { Text = "Who discovered penicillin?", Option1 = "Alexander Fleming", Option2 = "Marie Curie", Option3 = "Isaac Newton", Option4 = "Louis Pasteur", CorrectAnswerIndex = 0, Level = 4 });
                await DatabaseService.SaveQuestionAsync(new Question { Text = "What is the smallest unit of life?", Option1 = "Organ", Option2 = "Tissue", Option3 = "Cell", Option4 = "Molecule", CorrectAnswerIndex = 2, Level = 4 });
                await DatabaseService.SaveQuestionAsync(new Question { Text = "Which country has the most population?", Option1 = "USA", Option2 = "India", Option3 = "China", Option4 = "Russia", CorrectAnswerIndex = 2, Level = 4 });

                await DatabaseService.SaveQuestionAsync(new Question { Text = "What is the name of the first artificial satellite?", Option1 = "Voyager", Option2 = "Sputnik 1", Option3 = "Apollo 11", Option4 = "Hubble", CorrectAnswerIndex = 1, Level = 5 });
                await DatabaseService.SaveQuestionAsync(new Question { Text = "What is the speed of light?", Option1 = "100,000 km/s", Option2 = "200,000 km/s", Option3 = "300,000 km/s", Option4 = "150,000 km/s", CorrectAnswerIndex = 2, Level = 5 });
                await DatabaseService.SaveQuestionAsync(new Question { Text = "Who developed the theory of relativity?", Option1 = "Nikola Tesla", Option2 = "Isaac Newton", Option3 = "Stephen Hawking", Option4 = "Albert Einstein", CorrectAnswerIndex = 3, Level = 5 });
                await DatabaseService.SaveQuestionAsync(new Question { Text = "What is the most abundant gas in Earth's atmosphere?", Option1 = "Nitrogen", Option2 = "Carbon Dioxide", Option3 = "Oxygen", Option4 = "Hydrogen", CorrectAnswerIndex = 0, Level = 5 });
                await DatabaseService.SaveQuestionAsync(new Question { Text = "What year did the Titanic sink?", Option1 = "1918", Option2 = "1912", Option3 = "1920", Option4 = "1905", CorrectAnswerIndex = 1, Level = 5 });
                await DatabaseService.SaveQuestionAsync(new Question { Text = "What is the smallest prime number?", Option1 = "1", Option2 = "2", Option3 = "3", Option4 = "5", CorrectAnswerIndex = 1, Level = 5 });
                await DatabaseService.SaveQuestionAsync(new Question { Text = "What is the name of the galaxy we live in?", Option1 = "Andromeda", Option2 = "Milky Way", Option3 = "Sombrero", Option4 = "Whirlpool", CorrectAnswerIndex = 1, Level = 5 });
                await DatabaseService.SaveQuestionAsync(new Question { Text = "Who is known as the father of computers?", Option1 = "Charles Babbage", Option2 = "Alan Turing", Option3 = "John von Neumann", Option4 = "Bill Gates", CorrectAnswerIndex = 0, Level = 5 });
                await DatabaseService.SaveQuestionAsync(new Question { Text = "What is the approximate age of Earth?", Option1 = "4.5 billion years", Option2 = "3 billion years", Option3 = "2 billion years", Option4 = "1 billion years", CorrectAnswerIndex = 0, Level = 5 });
                await DatabaseService.SaveQuestionAsync(new Question { Text = "What is the main ingredient in glass?", Option1 = "Sand", Option2 = "Clay", Option3 = "Salt", Option4 = "Coal", CorrectAnswerIndex = 0, Level = 5 });
            }
        }

        public static Task<int> SavePlayerAsync(Player player)
        {
            return _database.InsertAsync(player);
        }

        public static Task<List<Player>> GetPlayersAsync()
        {
            return _database.Table<Player>().OrderByDescending(p => p.Prize).ThenByDescending(r => r.Round).ToListAsync();
        }

        public static Task<int> SaveQuestionAsync(Question question)
        {
            return _database.InsertAsync(question);
        }

        public static Task<List<Question>> GetQuestionsAsync()
        {
            return _database.Table<Question>().ToListAsync();
        }
    }
}
