using System.Net.Http.Json;
using System.Text.Json;

namespace KiralyBeadandoWinform
{
    internal static class Program
    {
        private static readonly HttpClient Client = new()
        {
            BaseAddress = new Uri("http://127.0.0.1:3000/"),
            Timeout = TimeSpan.FromSeconds(20)
        };

        public static List<Event> Events { get; private set; } = new();
        public static List<Organizer> Organizers { get; private set; } = new();

        public static async Task UpdateLists()
        {
            List<Event> events =
                await Client.GetFromJsonAsync<List<Event>>("events")
                ?? throw new JsonException("Az /events végpont üres választ adott.");
            List<Organizer> organizers =
                await Client.GetFromJsonAsync<List<Organizer>>("organizers")
                ?? throw new JsonException("Az /organizers végpont üres választ adott.");

            Events = events;
            Organizers = organizers;
        }

        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            Application.Run(new Form1());
        }
    }
}