using System;

namespace ChernobliGame
{
    public static class Auction

    {
        private static string[] items = { "Голубая ваагуна", "Огонь", "Ночная фурия", "Воздух - буря" };
        private static int[] prices = { 30, 50, 100, 150 };

        public static void Open(Player player)
        {
            Console.WriteLine("Добро пожаловать на аукцион!");
            Console.WriteLine("Доступные товары:");
            for (int i = 0; i < items.Length; i++)
            {
                Console.WriteLine($"{i + 1}. {items[i]} - {prices[i]} монет");
            }

            Console.Write("Выберите товар для покупки (введите номер товара): ");
            int choice = int.Parse(Console.ReadLine());

            if (choice < 1 || choice > items.Length)
            {
                Console.WriteLine("Неверный выбор товара.");
                return;
            }

            if (player.Money >= prices[choice - 1])
            {
                player.Money -= prices[choice - 1];
                Console.WriteLine($"Вы купили {items[choice - 1]}! У вас осталось {player.Money} монет.");
            }
            else
            {
                Console.WriteLine("У вас недостаточно денег для покупки этого товара.");
            }
        }
    }
}
