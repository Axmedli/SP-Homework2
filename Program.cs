using SP3;

int loading = 0;
bool isRunning = true;

Thread thread = new Thread(() =>
{
    while (loading <= 100 && isRunning)
    {
        Console.Write($"Loading: {loading}%   ");
        loading++;
        Thread.Sleep(500);
    }
});

List<string> menuItems =
[
    "Get All",
    "Add",
    "Edit",
    "Exit"
];

ConsoleKeyInfo key;
int count = 0;
Thread thread2 = new(() =>
{
    while (true)
    {

        for (int i = 0; i < menuItems.Count; i++)
        {
            if (i == count % menuItems.Count)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"> {menuItems[i]}");
                Console.ResetColor();
            }
            else Console.WriteLine($"  {menuItems[i]}");
        }

        key = Console.ReadKey(true);

        switch (key.Key)
        {
            case ConsoleKey.UpArrow:
                count--;
                break;

            case ConsoleKey.DownArrow:
                count++;
                break;

            case ConsoleKey.Enter:
                if (count == 0) GetAll();
                else if (count == 1) AddMenu();
                else if (count == 2) UpdateMenu();
                else if (count == 3)
                {
                    isRunning = false;
                    Environment.Exit(0);
                }
                break;
        }
        Console.Clear();
    }

});

thread.Start();
thread2.Start();




void GetAll()
{
    Console.Clear();
    Console.WriteLine("All autors\n");
    using var db = new LibraryContext();
    var autors = db.Authors.ToList();
    foreach (var autor in autors)
    {
        Console.WriteLine(autor);
    }

    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("Press any key to return to menu");
    Console.ResetColor();
    Console.ReadKey();
    Console.Clear();
}
void AddMenu()
{
    Console.Clear();

    Console.WriteLine("Add new autor\n");
    Console.Write("First name: ");
    string firstName = Console.ReadLine();
    Console.Write("Last name: ");
    string lastName = Console.ReadLine();
    using var db = new LibraryContext();
    var autor = new Author { FirstName = firstName, LastName = lastName };
    db.Authors.Add(autor);
    db.SaveChanges();
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("Press any key to return to menu");
    Console.ResetColor();
    Console.ReadKey();
    Console.Clear();
}

void UpdateMenu()
{
    Console.Clear();
    Console.WriteLine("Update author\n");

    using var db = new LibraryContext();
    var autors = db.Authors.ToList();

    if (autors.Count == 0)
    {
        Console.WriteLine("No authors found.");
        Console.ReadKey();
        return;
    }

    int count = 0;
    ConsoleKeyInfo key;

    while (true)
    {
        Console.Clear();
        for (int i = 0; i < autors.Count; i++)
        {
            if (i == count % autors.Count)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"> {autors[i].Id} {autors[i].FirstName} {autors[i].LastName}");
                Console.ResetColor();
            }
            else
            {
                Console.WriteLine($"  {autors[i].Id} {autors[i].FirstName} {autors[i].LastName}");
            }
        }

        key = Console.ReadKey(true);

        switch (key.Key)
        {
            case ConsoleKey.UpArrow:
                count--;
                if (count < 0) count = autors.Count - 1;
                break;

            case ConsoleKey.DownArrow:
                count++;
                if (count >= autors.Count) count = 0;
                break;
            
            case ConsoleKey.Escape:
                return;
            case ConsoleKey.Enter:
                var autor = autors[count];
                Console.Clear();
                Console.WriteLine("Edit author\n");

                Console.Write($"First name ({autor.FirstName}): ");
                string firstName = Console.ReadLine();
                if (!string.IsNullOrEmpty(firstName))
                    autor.FirstName = firstName;

                Console.Write($"Last name ({autor.LastName}): ");
                string lastName = Console.ReadLine();
                if (!string.IsNullOrEmpty(lastName))
                    autor.LastName = lastName;

                db.SaveChanges();
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Updated successfully. Press any key to return.");
                Console.ResetColor();
                Console.ReadKey();
                return;
        }
    }
}