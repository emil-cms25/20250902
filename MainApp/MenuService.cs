namespace MainApp;

internal static class MenuService
{
    private static string _option = "";
    public static void DisplayListView(List<string> name_list)
    {
        Console.WriteLine("--- Name List ---");
        foreach (string name in name_list)
        {
            Console.WriteLine(name);
        }
        Console.ReadKey();
    }
    public static void DisplayAddNameToList(List<string> name_list)
    {
        Console.WriteLine("Add to List");
        Console.Write("Enter name: ");
        string input_name = Console.ReadLine()!;
        if (!string.IsNullOrWhiteSpace(input_name))
        {
            name_list.Add(input_name);
        }
    }

    public static void DisplayMenuOptions()
    {
        Console.Clear();
        Console.WriteLine("---- MENU OPTIONS ----");
        Console.WriteLine("1. View List");
        Console.WriteLine("2. Add to list");
        Console.WriteLine("0. Exit Menu");

        Console.Write("Choose one option... ");
        _option = Console.ReadLine()!;

        Console.Clear();
    }


    public static void MainMenu()
    {
        List<string> name_list = [];
        do
        {
            DisplayMenuOptions();

            switch (_option)
            {
                case "1":
                    DisplayListView(name_list);
                    break;

                case "2":
                    DisplayAddNameToList(name_list);
                    break;

                case "0":
                    Environment.Exit(0);
                    break;

                default:
                    break;
            }


        }
        while (true);
    }

   
}
