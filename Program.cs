// See https://aka.ms/new-console-template for more information
using кр1._2;


{
    Console.OutputEncoding = System.Text.Encoding.UTF8;

    var storage = new Archive<Quest>();

    storage.ItemAdded += (quest) =>
    {
        Console.WriteLine($"загружен квест: {quest.Name} | {quest.Status} | {quest.Reward}");
    };

    storage.ItemSelected += (quest) =>
    {
        Console.WriteLine($"выбран квест: {quest.Name} | {quest.Status} | {quest.Reward}");
    };
    string filePath = "quests.txt";
    Console.WriteLine("3агрузка...");
    await LoadQuestsAsync(filePath, storage);
    Console.WriteLine("загрузка завершена");

    var activeFilter = new ActiveQuestFilter();
    var expensiveFilter = new ExpensiveQuestFilter();

    var activeQuests = storage.GetFilteredItems(activeFilter);
    Console.WriteLine("создана ленивая выборка активных квестов. до перебора квесты еще не выбраны. начинаем перебор активных квестов");
    foreach (var quest in activeQuests)
    {
        Console.WriteLine($"aктивный квест: {quest}");
    }

    Console.WriteLine("дорогие квесты:");
    foreach (var quest in storage.GetFilteredItems(expensiveFilter))
    {
        Console.WriteLine($"дорогой квест: {quest}");
    }
    Console.ReadKey();


}

static async Task LoadQuestsAsync(string filePath, Archive<Quest> storage)
    {
        if (!File.Exists(filePath))
        {
            Console.WriteLine("файл не найден");
            string[] sampleLines = {
                "Find Sword;Active;100",
                "Defeat Boss;Locked;500",
                "Talk to NPC;Completed;50",
                "Collect Herbs;Active;30",
                "Open Gate;Locked;200",
                "Save Village;Active;300",
                "Find Secret Room;Completed;150",
                "Kill Dragon;Locked;1000"
            };
            await File.WriteAllLinesAsync(filePath, sampleLines);
        }
        string[] lines = await File.ReadAllLinesAsync(filePath);

        foreach (string line in lines)
        {
            if (string.IsNullOrWhiteSpace(line))
                continue;

            string[] parts = line.Split(';');
            if (parts.Length != 3)
            {
                Console.WriteLine($"некорректная строка: {line}");
                continue;
            }

            string name = parts[0].Trim();
            string status = parts[1].Trim();
            if (!int.TryParse(parts[2].Trim(), out int reward))
            {
                Console.WriteLine($"неверное значение награды: {line}");
                continue;
            }

            Quest quest = new Quest(name, status, reward);
            storage.Add(quest);
        }
    }

