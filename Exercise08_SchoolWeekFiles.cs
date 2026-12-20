namespace Exercise08
{
    class Program
    {
        static async Task Main()
        {
            Directory.SetCurrentDirectory(AppContext.BaseDirectory);

            Task monday = File.WriteAllTextAsync("monday.txt", "Math, Programming");
            Task tuesday = File.WriteAllTextAsync("tuesday.txt", "English, History");
            Task wednesday = File.WriteAllTextAsync("wednesday.txt", "PE, Physics");
            await Task.WhenAll(monday, tuesday, wednesday);

            Console.WriteLine("3 files saved.");

            Task<string> mondayText = File.ReadAllTextAsync("monday.txt");
            Task<string> tuesdayText = File.ReadAllTextAsync("tuesday.txt");
            Task<string> wednesdayText = File.ReadAllTextAsync("wednesday.txt");
            string[] days = await Task.WhenAll(mondayText, tuesdayText, wednesdayText);

            Console.WriteLine($"Monday: {days[0]}");
            Console.WriteLine($"Tuesday: {days[1]}");
            Console.WriteLine($"Wednesday: {days[2]}");
        }
    }
}
