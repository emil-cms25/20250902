
List<string> name_list = [];

Console.WriteLine("Hej och välkommen. ");

string answer = "";
do
{
    Console.Write("Ange ett namn: ");

    string input_name = Console.ReadLine()!;

    if (!string.IsNullOrEmpty(input_name))
    {
        name_list.Add(input_name);
    }

    Console.Write("Vill du addera ett nytt namn? (y/n): ");
    answer = Console.ReadLine()!;


}
while (answer == "y");

Console.Clear();

Console.WriteLine("Namnlista: ");


foreach (string name in name_list)
{

    Console.WriteLine(name);
}

Console.ReadKey();