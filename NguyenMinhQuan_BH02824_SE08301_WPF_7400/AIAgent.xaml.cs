using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using Newtonsoft.Json;
using System.Net.Http;

namespace NguyenMinhQuan_BH02824_SE08301_WPF_7400
{
    /// <summary>
    /// Interaction logic for AIAgent.xaml
    /// </summary>
    public partial class AIAgent : Window
    {
        public AIAgent()
        {
            InitializeComponent();
        }

        string connectionString = @"Server=localhost\SQLEXPRESS;Database=BH02824_NguyenMinhQuan_SE08301_DatabaseDesignDevelopment_ASM;Trusted_Connection=True;TrustServerCertificate=True;";
        string API_KEY = "AIzaSyAsQkfSmQQnkLV4VQNyuNO9Mxy2w5mJG2E";

        public class ChatMessage
        {
            public string Sender { get; set; }
            public string Message { get; set; }

            public override string ToString()
            {
                return $"{Sender}: {Message}";
            }
        }

        public class Result
        {
            public bool Success { get; set; }
            public string Message { get; set; }
        }

        public Result AddCategory(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return new Result { Success = false, Message = "Category name is required" };
            
            SqlConnection conn = new SqlConnection(connectionString);
            try
            {
                conn.Open();
                string addQuery = "insert into Category (category_name) values (@name)";
                SqlCommand cmd = new SqlCommand(addQuery, conn);
                cmd.Parameters.AddWithValue("@name", name);
                int row = cmd.ExecuteNonQuery();
                if (row > 0)
                {
                    AdminForm form = Application.Current.Windows
                    .OfType<AdminForm>()
                    .FirstOrDefault();

                    if (form != null)
                    {
                        form.loadCategory();
                    }
                    return new Result
                    {
                        Success = true,
                        Message = $"Category tag {name} has been added!"
                    };
                }
                else
                {
                    return new Result
                    {
                        Success = false,
                        Message = "Insert failed!"
                    };
                }
            }
            catch (Exception ex)
            {
                return new Result { Success = false, Message = ex.Message };
            }
        }

        private async void Send_Click(object sender, RoutedEventArgs e)
        {
            string userMessage = txtMessage.Text;

            chatList.Items.Add(new ChatMessage
            {
                Sender = "User",
                Message = userMessage
            });

            txtMessage.Clear();

            string aiResponse = await ProcessAI(userMessage);

            chatList.Items.Add(new ChatMessage
            {
                Sender = "AI",
                Message = aiResponse
            });
        }

        private async Task<string> ProcessAI(string message)
        {
            string prompt =
        $@"
User message: {message}

If the user wants to create a category return JSON:

Example:
{{""action"":""add_category"",""name"":""<category_name>""}}

Replace <category_name> with the name from the user message.

If user does not want to create category return:

{{""action"":""chat""}}

IMPORTANT:
Return JSON ONLY.
No explanation.
No markdown.
";

            var body = new
            {
                contents = new[]
                {
            new
            {
                parts = new[]
                {
                    new { text = prompt }
                }
            }
        }
            };

            var json = JsonConvert.SerializeObject(body);

            using (HttpClient client = new HttpClient())
            {
                var response = await client.PostAsync(
    $"https://generativelanguage.googleapis.com/v1beta/models/gemini-2.5-flash:generateContent?key={API_KEY}",
    new StringContent(json, Encoding.UTF8, "application/json"));

                string result = await response.Content.ReadAsStringAsync();

                return HandleAIResponse(result);
            }
        }

        private string HandleAIResponse(string json)
        {
            try
            {
                dynamic data = JsonConvert.DeserializeObject(json);

                if (data.candidates == null)
                {
                    return "AI API error: " + json;
                }

                string text = data.candidates[0].content.parts[0].text;

                text = text.Replace("```json", "")
                           .Replace("```", "")
                           .Trim();

                dynamic command = JsonConvert.DeserializeObject(text);

                if (command.action == "add_category")
                {
                    string name = command.name;

                    Result result = AddCategory(name);

                    return result.Message;
                }

                return text;
            }
            catch (Exception ex)
            {
                return "AI response parse error: " + ex.Message;
            }
        }


    }
}
