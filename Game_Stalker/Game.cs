namespace ChernobliGame
{
    public class Game
    {
        private Player player;

        public void Start()
        {
            Console.WriteLine("Добро пожаловать в игру Чернобыль!");
            Console.WriteLine("Отсюда мало кто выбирался...");
            Console.Write("Введите ваше имя: ");
            string playerName = Console.ReadLine();
            player = new Player(playerName);

            ChooseFaction();//группировка 
            Console.WriteLine();
            Console.WriteLine("Ваша броня - Пулфарм");
            Console.WriteLine();
            ChooseArtifact(); //артефакты 
            Gamw();
        }

        private void ChooseFaction()
        {
            Console.WriteLine("Выберите вашу группировку:");
            Console.WriteLine();
            Console.WriteLine("1. Рубеж");
            Console.WriteLine("2. Наемники");
            string choice = Console.ReadLine();
            if (choice == "1")
            {
                player.SetFaction("Рубеж");
            }
            else if (choice == "2")
            {
                player.SetFaction("Наемники");
            }
            else
            {
                Console.WriteLine("Неверный выбор! Пожалуйста, выберите 1 или 2.");
                ChooseFaction(); 
            }
            Console.WriteLine();
        }

        

        private void ChooseArtifact()
        {
            Console.WriteLine("Выберите артефакт:");
            Console.WriteLine();
            for (int i = 0; i < Art.Artifacts.Length; i++)
            {
                Console.WriteLine($"{i + 1}. {Art.Artifacts[i].Name} (Пулестойкость: {Art.Artifacts[i].BulletResistance}, Огнеотталкивающая: {Art.Artifacts[i].FireResistance})");
            }

            int art_ra = int.Parse(Console.ReadLine()) - 1;
            player.SetArtifact(Art.Artifacts[art_ra]);
            Console.WriteLine();
        }

        private void Gamw()
        {
            bool isPlaying = true;
            while (isPlaying)
            {
                Console.WriteLine("Выберите действие: (1) Исследовать базу, (2) Исследовать опасную зону, (3) Аукцион, (4) Калькулятор характеристик, (5) Выход");
                string action = Console.ReadLine();
                Console.WriteLine();
                switch (action)
                {
                    case "1":
                        ExploreBase();
                        break;
                    case "2":
                        ExploreDangerZone();
                        break;
                    case "3":
                        Auction.Open(player);
                        break;
                    case "4":
                        ShowCharacteristics();
                        break;
                    case "5":
                        isPlaying = false;
                        break;
                    default:
                        Console.WriteLine("Неверный выбор!");
                        break;
                }
            }
            Console.WriteLine("Спасибо за игру!");
        }

        private void ShowCharacteristics()
        {
            Console.WriteLine("Ваши характеристики:");
            Console.WriteLine();
            int t1 = player.Artifact.BulletResistance;
            int t2 = player.Artifact.FireResistance;
            Console.WriteLine();
            Console.WriteLine($"Пулестойкость: {t1}");
            Console.WriteLine($"Огнеотталкивающая: {t2}");
        }

        private void ExploreBase()
        {
            Console.WriteLine();
            Console.WriteLine("Вы исследуете базу...");
            Console.WriteLine();
            Random rand = new Random();
            int sum = rand.Next(1, 51); 
            player.Money += sum;
            Console.WriteLine($"Вы нашли {sum} монет на базе. У вас теперь {player.Money} монет.");
            Console.WriteLine();
        }

        private void ExploreDangerZone()
        {
            Console.WriteLine();
            Console.WriteLine("Вы исследуете опасную зону...");
            Random rand = new Random();
            int tr = rand.Next(1, 101); 

            if (tr <= 30) // 30% шанс встретить врага
            {
                Console.WriteLine("Вы столкнулись с врагом! Вы проиграли 50 монет!");
                player.Money = Math.Max(0, player.Money - 50);
            }
            else
            {
                int ap = rand.Next(1, 101);
                if (ap <= 50) 
                {
                    int moneyplus = rand.Next(1, 51);
                    player.Money += moneyplus;
                    Console.WriteLine($"Вы нашли {moneyplus} монет в опасной зоне. У вас теперь {player.Money} монет.");
                }
                else
                {
                    Console.WriteLine("Вы не нашли ничего полезного, только мусор.");

                }
            }
            Console.WriteLine();
        }
    }
}
