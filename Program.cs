using OOAPLAB8;

public class Program
{
    public static void Main()
    {
        DoublyLinkedList<PhoneBookEntry> phoneBook = new DoublyLinkedList<PhoneBookEntry>();

        phoneBook.AddLast(new PhoneBookEntry("Іван Петренко", "+380501234567", "ivan@example.com"));
        phoneBook.AddLast(new PhoneBookEntry("Марія Коваль", "+380671112233", "maria@example.com"));
        phoneBook.AddLast(new PhoneBookEntry("Олексій Шевченко", "+380931234567", "oleksii@example.com"));
        phoneBook.AddFirst(new PhoneBookEntry("Анна Сокол", "+380631234567", "anna@example.com"));

        Console.WriteLine("=== Телефонна книга ===\n");

        // Отримуємо ітератор
        IIterator<PhoneBookEntry> iterator = phoneBook.CreateIterator();

        // Обхід 
        Console.WriteLine("Обхід списку в прямому порядку:");
        for (PhoneBookEntry entry = iterator.First(); !iterator.IsDone(); entry = iterator.Next())
        {
            Console.WriteLine(entry);
        }

        Console.WriteLine("\nПовторний обхід (з початку):");
        iterator.First();
        while (!iterator.IsDone())
        {
            Console.WriteLine(iterator.CurrentItem());
            iterator.Next();
        }

        Console.WriteLine($"\nКількість записів: {phoneBook.Count}");
        var toDelete = new PhoneBookEntry("Марія Коваль", "+380671112233", "maria@example.com");
        phoneBook.Remove(toDelete);
        Console.WriteLine($"Після видалення Марії Коваль залишилось: {phoneBook.Count}");

        Console.WriteLine("\nОновлений список:");
        iterator = phoneBook.CreateIterator();
        for (var entry = iterator.First(); !iterator.IsDone(); entry = iterator.Next())
        {
            Console.WriteLine(entry);
        }
    }
}