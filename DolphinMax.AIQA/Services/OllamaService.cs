using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using DolphinMax.AIQA.Models;

namespace DolphinMax.AIQA.Services
{
    public class OllamaService
    {
        private readonly string apiUrl = "http://localhost:11434/api/generate";
        private readonly string model = "llama3";

        public List<LoginTestCase> GenerateLoginTestCases()
        {
            try
            {
                using (var client = new HttpClient())
                {
                    string prompt = @"
Generate realistic login test cases for OrangeHRM.

Known behavior:
- Leading/trailing spaces in username or password should fail unless explicitly trimmed by system.
- Blank fields should fail.
- Wrong credentials should fail.
- Correct credentials should pass.

Use these valid credentials:
Username: Admin
Password: admin123

Return JSON only in this format:

[
  {
    ""Description"": """",
    ""Username"": """",
    ""Password"": """",
    ""ShouldSucceed"": true
  }
]
";

                    var requestObj = new
                    {
                        model = model,
                        prompt = prompt,
                        stream = false
                    };

                    var json = JsonConvert.SerializeObject(requestObj);

                    var content = new StringContent(json, Encoding.UTF8, "application/json");

                    var response = client.PostAsync(apiUrl, content).Result;

                    var responseText = response.Content.ReadAsStringAsync().Result;

                    JObject fullResponse = JObject.Parse(responseText);

                    string rawOutput = fullResponse["response"].ToString();

                    string cleanJson = CleanJson(rawOutput);

                    return JsonConvert.DeserializeObject<List<LoginTestCase>>(cleanJson);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ollama Error: " + ex.Message);

                return new List<LoginTestCase>();
            }
        }

        private string CleanJson(string input)
        {
            input = input.Trim();

            input = input.Replace("```json", "");
            input = input.Replace("```", "");

            int start = input.IndexOf("[");
            int end = input.LastIndexOf("]");

            if (start >= 0 && end > start)
            {
                return input.Substring(start, end - start + 1);
            }

            return "[]";
        }
    }
}