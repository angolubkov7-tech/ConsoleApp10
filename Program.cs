using System;
using System.Collections.Generic;

namespace MEdvedev
{
    public class Person
    {
        private string name;
        public Person(string name) {this.name = name; }
        public string Name { get { return name; } }
    }

    public class Team
    {
        private string name;
        private List<Person> players;

        public Team(string name, int Count)
        {
            this.name = name;
            this.players = new List<Person>();
            for(int i = 0; i < Count; i++)
            {
                players.Add(new Person($"{name} -- {i}"));
            }
        }

        public string Name { get { return name; } } 
        public int Count { get { return players.Count; } }
    }

    public interface IGame
    {
        string Name { get; }
        Team Play(List<Team> teams);
    }

    public abstract class Game : IGame
    {
        public abstract string Name { get; }
        public abstract Team Play(List<Team> teams);

        protected static Random rnd = new Random();

        public override string ToString()
        {
            return Name;
        }
    }

    public class BeachGame : Game
    {
        public override string Name { get { return "Пляж"; } }
        public override Team Play(List<Team> teams)
        {
            Console.WriteLine("  Бег по песку. Каждая команда выставила по 5 бегунов.");
            return teams[rnd.Next(teams.Count)];
        }
    }

    public class MousetrapGame : Game
    {
        public override string Name { get { return "Мышеловка"; } }
        public override Team Play(List<Team> teams)
        {
            Console.WriteLine("  Ловим мышей на скорость. Побеждает самая ловкая команда.");
            return teams[rnd.Next(teams.Count)];
        }
    }

    public class SeaGame : Game
    {
        public override string Name { get { return "Море"; } }
        public override Team Play(List<Team> teams)
        {
            Console.WriteLine("  Эстафета в воде. Плывём по 3 человека от команды.");
            return teams[rnd.Next(teams.Count)];
        }
    }

    public class FishingGame : Game
    {
        public override string Name { get { return "Рыбалка"; } }
        public override Team Play(List<Team> teams)
        {
            Console.WriteLine("  Кто больше поймает рыбы за 10 минут.");
            return teams[rnd.Next(teams.Count)];
        }
    }

    public class PostmenGame : Game
    {
        public override string Name { get { return "Почтальоны"; } }
        public override Team Play(List<Team> teams)
        {
            Console.WriteLine("  Доставить письмо по адресу быстрее всех.");
            return teams[rnd.Next(teams.Count)];
        }
    }

    public class SlideGame : Game
    {
        public override string Name { get { return "Горка"; } }
        public override Team Play(List<Team> teams)
        {
            Console.WriteLine("  Спуск с горки на скорость. По 4 участника от команды.");
            return teams[rnd.Next(teams.Count)];
        }
    }

    public class ArcheryGame : Game
    {
        public override string Name { get { return "Стрельба из лука"; } }
        public override Team Play(List<Team> teams)
        {
            Console.WriteLine("  По 3 стрелка от команды. Побеждает команда с наибольшим числом очков.");
            return teams[rnd.Next(teams.Count)];
        }
    }

    public class BigRaces
    {
        private List<Team> teams;
        private List<IGame> games;

        public BigRaces(List<Team> teams, List<IGame> games)
        {
            this.teams = teams;
            this.games = games;
        }

        public void AddGame(IGame game)
        {
            games.Add(game);
        }

        public void PlayAll()
        {
            Console.WriteLine("=== БОЛЬШИЕ ГОНКИ ===");
            Console.WriteLine("Команды: " + string.Join(", ", teams));
            Console.WriteLine();

            for (int i = 0; i < games.Count; i++)
            {
                IGame game = games[i];
                Console.WriteLine($"--- Игра {i + 1}: {game.Name} ---");
                Team winner = game.Play(teams);
                Console.WriteLine($"  Победитель: {winner.Name}");
                Console.WriteLine();
            }
        }
    }

    class Program
    {
        public static void Main()
        {

            List<Team> teams = new List<Team>
            {
                new Team("Россия", 15),
                new Team("Франция", 15),
                new Team("Китай", 15),
                new Team("Казахстан", 15)
            };

            List<IGame> games = new List<IGame>
            {
                new BeachGame(),
                new MousetrapGame(),
                new SeaGame(),
                new FishingGame(),
                new PostmenGame(),
                new SlideGame(),
                new ArcheryGame()
            };

            BigRaces bigRaces = new BigRaces(teams, games);
            bigRaces.PlayAll();
        }
    }


}