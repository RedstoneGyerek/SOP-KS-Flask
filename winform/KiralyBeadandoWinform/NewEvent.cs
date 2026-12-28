using System.Net.Http.Json;

namespace KiralyBeadandoWinform
{
    public partial class NewEvent : Form
    {
        public NewEvent()
        {
            InitializeComponent();

            msgbox.Text = "";
        }

        private async void button1_Click(object sender, EventArgs e)
        {
            Organizer? o = Program.Organizers.Find(x => x.OrganizerCode == org_input.Text.Trim());
            if (o is null)
            {
                msgbox.Text = "A megadott szervező nem létezik!";
                return;
            }

            if (string.IsNullOrWhiteSpace(title_input.Text))
            {
                msgbox.Text = "A cím mező nem lehet üres!";
                return;
            }

            if (string.IsNullOrWhiteSpace(type_input.Text))
            {
                msgbox.Text = "A típus mező nem lehet üres!";
                return;
            }

            if (string.IsNullOrWhiteSpace(date_input.Text))
            {
                msgbox.Text = "A dátum mező nem lehet üres!";
                return;
            }
            else
            {
                if (!DateTime.TryParse(date_input.Text, out DateTime date))
                {
                    msgbox.Text = "A dátum mező nem megfelelő formátumú!";
                    return;
                }
            }

            if (string.IsNullOrWhiteSpace(stime_input.Text))
            {
                msgbox.Text = "A kezdő idő mező nem lehet üres!";
                return;
            }
            else
            {
                if (!TimeOnly.TryParse(stime_input.Text, out TimeOnly time))
                {
                    msgbox.Text = "A kezdő idő mező nem megfelelő formátumú!";
                    return;
                }
            }

            if (string.IsNullOrWhiteSpace(etime_input.Text))
            {
                msgbox.Text = "A befejező idő mező nem lehet üres!";
                return;
            }
            else
            {
                if (!TimeOnly.TryParse(etime_input.Text, out TimeOnly time))
                {
                    msgbox.Text = "A befejező idő mező nem megfelelő formátumú!";
                    return;
                }
                else
                {
                    if (TimeOnly.Parse(stime_input.Text) >= TimeOnly.Parse(etime_input.Text))
                    {
                        msgbox.Text = "A kezdő idő nem lehet nagyobb vagy egyenlő mint a befejező időv!";
                        return;
                    }
                }
            }

            button1.Enabled = false;
            msgbox.Text = "";

            try
            {
                using HttpResponseMessage response = await Program.Client.PostAsJsonAsync("events", new EventNew()
                {
                    OrganizerCode = org_input.Text.Trim(),
                    Title = title_input.Text.Trim(),
                    EventDate = date_input.Text.Trim(),
                    StartTime = stime_input.Text.Trim(),
                    EndTime = etime_input.Text.Trim(),
                    EventType = type_input.Text.Trim(),
                    Description = desc_input.Text.Trim()
                });

                string responseMessage = await GetResponseMessageAsync(response);
                msgbox.Text = response.IsSuccessStatusCode
                    ? $"Az esemény létrehozása sikeres. HTTP {(int)response.StatusCode}. Bezárhatja ezt az ablakot."
                    : $"Hiba (HTTP {(int)response.StatusCode}): {responseMessage}";
            }
            catch (HttpRequestException ex)
            {
                msgbox.Text = $"Hiba történt a kérés elküldése közben: {ex.Message}";
            }
            catch (TaskCanceledException ex)
            {
                msgbox.Text = $"A kérés időtúllépés miatt megszakadt: {ex.Message}";
            }
            catch (System.Text.Json.JsonException ex)
            {
                msgbox.Text = $"Hiba történt a válasz feldolgozása közben: {ex.Message}";
            }
            finally
            {
                button1.Enabled = true;
            }
        }

        private static async Task<string> GetResponseMessageAsync(HttpResponseMessage response)
        {
            string content = await response.Content.ReadAsStringAsync();
            if (string.IsNullOrWhiteSpace(content))
            {
                return response.ReasonPhrase ?? "A szerver nem küldött részletes üzenetet.";
            }

            try
            {
                using System.Text.Json.JsonDocument document =
                    System.Text.Json.JsonDocument.Parse(content);
                if (document.RootElement.ValueKind == System.Text.Json.JsonValueKind.Object)
                {
                    if (document.RootElement.TryGetProperty("error", out var error) &&
                        error.ValueKind == System.Text.Json.JsonValueKind.String)
                    {
                        return error.GetString()!;
                    }

                    if (document.RootElement.TryGetProperty("message", out var message) &&
                        message.ValueKind == System.Text.Json.JsonValueKind.String)
                    {
                        return message.GetString()!;
                    }
                }
            }
            catch (System.Text.Json.JsonException)
            {
                // A nem JSON válasz törzsét is megmutatjuk.
            }

            return content;
        }
    }
}
