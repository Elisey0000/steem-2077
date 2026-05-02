using System;
using System.IO;

string filePath = "GameLibrary.txt";

Console.Write("Добро пожаловать в программу Steem 2077! Здесь вы можете добавить игры в библиотеку, сколько игр Вы хотите добавить? ");
int quantity = int.Parse(Console.ReadLine());

for(int i = 0; i < quantity; i++)
{
    Console.Write("Введите название игры: ");
    string name = Console.ReadLine();

    Console.Write("Введите жанр игры: ");
    string genre = Console.ReadLine();

    Console.Write("Введите разработчика: ");
    string developer = Console.ReadLine();

    if (File.Exists(filePath))
    {
        string gameInfo = $" жанр игры: {genre}; (Название игры: {name}, Разработчик: {developer})";
        File.AppendAllText(filePath, gameInfo + "\n");
        Console.WriteLine("Текст добавлен в файл.");
    }
    else
    {
        Console.WriteLine("Файл не найден");
    }
}
string content = File.ReadAllText(filePath);