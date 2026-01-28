using System.Net.Http;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Collections.Generic;
using Newtonsoft.Json.Linq;

namespace VolunTap.Services
{
    public class LMStudioService
    {
        //private readonly string _apiUrl = "http://localhost:1234/v1/chat/completions";
        private readonly string _apiUrl = "https://0245-81-196-230-4.ngrok-free.app/v1/chat/completions";
        private readonly string _model = "meta-llama-3-8b-instruct";
        public async Task<string> GenereazaDescriereEveniment(string titluEveniment)
        {
            string promptSystem = "Esti un generator de descrieri pentru evenimente de voluntariat. Raspunde scurt, clar si precis, fara alte comentarii. Folosind limba romana";

            string promptUser = $"Genereaza o descriere scurta, clara si precisa pentru urmatorul eveniment de voluntariat: {titluEveniment}";

            var requestBody = new JObject
            {
                ["model"] = _model,
                ["messages"] = new JArray
        {
            new JObject { ["role"] = "system", ["content"] = promptSystem },
            new JObject { ["role"] = "user", ["content"] = promptUser }
        },
                ["max_tokens"] = 256
            };

            using (var client = new HttpClient())
            {
                var content = new StringContent(requestBody.ToString(), Encoding.UTF8, "application/json");
                var response = await client.PostAsync(_apiUrl, content);
                var result = await response.Content.ReadAsStringAsync();

                try
                {
                    var obj = JObject.Parse(result);
                    var descriere = (string)obj["choices"][0]["message"]["content"];
                    return CleanGeneratedText.CleanText(descriere.Trim());
                }
                catch
                {
                    return "Eroare: nu s-a putut genera descrierea.";
                }
            }
        }

        public async Task<string> GenereazaTitluComplexAsync(string titluScurt)
        {
            string promptSystem = "Esti un generator de titluri mai descriptive pentru evenimente de voluntariat.   Raspunde scurt, clar si precis, fara alte comentarii. Folosind limba romana. Scrie direct titlul";
            string promptUser = $"Genereaza un titlu complex si atractiv pentru urmatorul eveniment: {titluScurt}";

            var requestBody = new JObject
            {
                ["model"] = _model,
                ["messages"] = new JArray
        {
            new JObject { ["role"] = "system", ["content"] = promptSystem },
            new JObject { ["role"] = "user", ["content"] = promptUser }
        },
                ["max_tokens"] = 50
            };

            using (var client = new HttpClient())
            {
                var content = new StringContent(requestBody.ToString(), Encoding.UTF8, "application/json");
                var response = await client.PostAsync(_apiUrl, content);
                var result = await response.Content.ReadAsStringAsync();

                try
                {
                    var obj = JObject.Parse(result);
                    var titluGenerat = (string?)obj?["choices"][0]["message"]["content"];
                    return CleanGeneratedText.CleanText(titluGenerat.Trim());
                }
                catch
                {
                    return null;
                }
            }
        }

        public async Task<string> GenereazaSugestieMembriAsync(string titluEveniment)
        {
            string promptSystem = "Esti un asistent pentru planificare evenimente de voluntariat. Recomanda un numar optim de membri pentru un eveniment cu titlul dat. Raspunde DOAR cu numarul recomandat, fara alte explicatii sau texte suplimentare.";
            string promptUser = $"Recomanda numarul de membri pentru evenimentul: {titluEveniment}";

            var requestBody = new JObject
            {
                ["model"] = _model,
                ["messages"] = new JArray
        {
            new JObject { ["role"] = "system", ["content"] = promptSystem },
            new JObject { ["role"] = "user", ["content"] = promptUser }
        },
                ["max_tokens"] = 64
            };

            using (var client = new HttpClient())
            {
                var content = new StringContent(requestBody.ToString(), Encoding.UTF8, "application/json");
                var response = await client.PostAsync(_apiUrl, content);
                var result = await response.Content.ReadAsStringAsync();

                try
                {
                    var obj = JObject.Parse(result);
                    var text = (string)obj["choices"][0]["message"]["content"];
                    return text.Trim();
                }
                catch
                {
                    return "Sugestie AI indisponibila.";
                }
            }
        }




    }
}
