namespace KiralyBeadandoWinform
{
    public partial class DeleteEvent : Form
    {
        public DeleteEvent()
        {
            InitializeComponent();

            msgbox.Text = "";
        }

        private async void button1_Click(object sender, EventArgs e)
        {
            try
            {
                Event? esemeny = Program.Events.Find(x => x.EventId == int.Parse(id_input.Text.Trim()));
                if (esemeny is null)
                {
                    msgbox.Text = "A megadott esemény nem létezik!";
                    return;
                }
            }
            catch (FormatException)
            {
                msgbox.Text = "Az esemény azonosító mező csak pozitív egész szám lehet!";
                return;
            }

            button1.Enabled = false;
            msgbox.Text = "";

            try
            {
                using HttpResponseMessage response = await Program.Client.DeleteAsync($"events/{int.Parse(id_input.Text.Trim())}");

                string responseMessage = await GetResponseMessageAsync(response);
                msgbox.Text = response.IsSuccessStatusCode
                    ? $"Az esemény törlése sikeres. HTTP {(int)response.StatusCode}. Bezárhatja ezt az ablakot."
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
