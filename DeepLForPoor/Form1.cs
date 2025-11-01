using Newtonsoft.Json;
using System.Net.Http;
using System.Text;

namespace DeepLForPoor
{
    public partial class Form1 : Form
    {
        private readonly string apiKey = "32f95300-269d-49d0-b016-a700993b1151:fx";
        private readonly HttpClient client = new HttpClient();

        public Form1()
        {
            InitializeComponent();
            LoadLanguage();
        }

        private void LoadLanguage()
        {
            cmbFromLanguage.Items.AddRange(new string[] { "EN", "UK", "IT", "DE", "FR", "BG" });
            cmbToLanguage.Items.AddRange(new string[] { "EN", "UK", "IT", "DE", "FR", "BG" });
            cmbFromLanguage.SelectedItem = "UK";
            cmbToLanguage.SelectedItem = "EN";
        }

        private async void btnTranslate_Click(object sender, EventArgs e)
        {
            string text = txtFrom.Text.Trim();

            if (string.IsNullOrEmpty(text))
            {
                MessageBox.Show("Заповніть поле вводу");
                return;
            }

            btnTranslate.Enabled = false;
            txtFrom.Clear();

            try {
                string from = cmbFromLanguage.SelectedItem.ToString()!;
                string to = cmbToLanguage.SelectedItem.ToString()!;

                var parametrs = new Dictionary<string, string>
                {
                    {"auth_key", apiKey },
                    { "text", text },
                    { "source_lang", from },
                    { "target_lang", to }
                };

                using var content = new FormUrlEncodedContent(parametrs);
                using var responce = await client.PostAsync("https://api-free.deepl.com/v2/translate", content);

                responce.EnsureSuccessStatusCode();

                string json = await responce.Content.ReadAsStringAsync();

                var translate = JsonConvert.DeserializeObject<TranslationsResponce>(json);


                if(translate?.translations != null && translate.translations.Count > 0)
                {
                    txtTo.Text = translate.translations[0].text;
                }
                else
                {
                    txtTo.Text = "Переклад не отримано";
                }
            }

            catch(Exception ex)
            {
                txtTo.Text = ex.Message;
            }

            btnTranslate.Enabled = true;


        }


        private void txtFrom_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
