
int pointer = 50;
int count = 0;

foreach (var number in GetNumbers())
{
    string direction = number.Substring(0, 1);
    int stepps = int.Parse(number.Substring(1, number.Length - 1));

    if (direction == "R")
    {
        for (int i = 0; i < stepps; i++)
        {
            pointer++;

            if (pointer == 100)
            {
                pointer = 0;
            }

            if (pointer == 0)
            {
                count++;
            }

        }
    }
    else
    {
        for (int i = 0; i < stepps; i++)
        {
            pointer--;
            if (pointer == -1)
            {
                pointer = 99;
            }
            if (pointer == 0)
            {
                count++;
            }

        }
    }
}

Console.WriteLine(count);
Console.ReadLine();

static List<string> GetNumbers()
{
    var path = System.IO.Path.Combine(System.AppContext.BaseDirectory, "numbers.txt");

    if (!System.IO.File.Exists(path))
    {
        return new List<string>();
    }

    try
    {
        // ReadAllLines returns string[]; wrap in List<string> to match signature.
        return new List<string>(System.IO.File.ReadAllLines(path));
    }
    catch (System.Exception)
    {
        // On any error (IO, permissions, etc.) return an empty list.
        return new List<string>();
    }
}