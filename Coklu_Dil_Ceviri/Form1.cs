using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Coklu_Dil_Ceviri
{
    public partial class Form1 : Form
    {
        private static readonly HttpClient httpClient = new HttpClient();

        private const string ApiBaseUrl = "https://translation.googleapis.com/language/translate/v2";

        private const string ApiEnvVarName = "GOOGLE_TRANSLATE_API_KEY";

        private readonly string _apiKey;

        private readonly Dictionary<string, string> languages = new Dictionary<string, string>
        {
            { "Türkçe", "tr" },
            { "Ýngilizce", "en" },
            { "Almanca", "de" },
            { "Fransýzca", "fr" },
            { "Ýspanyolca", "es" },
            { "Ýtalyanca", "it" },
            { "Portekizce", "pt" },
            { "Rusça", "ru" },
            { "Arapça", "ar" },
            { "Çince (Basitleþtirilmiþ)", "zh-CN" }
        };

        public Form1()
        {
            InitializeComponent();

            _apiKey = Environment.GetEnvironmentVariable(ApiEnvVarName);

            this.Load += Form1_Load;
            btnTranslate.Click += BtnTranslate_Click;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cmbFrom.DataSource = new BindingSource(languages, null);
            cmbFrom.DisplayMember = "Key";
            cmbFrom.ValueMember = "Value";

            cmbTo.DataSource = new BindingSource(new Dictionary<string, string>(languages), null);
            cmbTo.DisplayMember = "Key";
            cmbTo.ValueMember = "Value";

            cmbFrom.SelectedValue = "tr";
            cmbTo.SelectedValue = "en";

            if (string.IsNullOrWhiteSpace(_apiKey))
            {
                lblStatus.Text = "API anahtarý bulunamadý! Ortam deðiþkenini ayarla.";
                lblStatus.ForeColor = System.Drawing.Color.Red;
            }
            else
            {
                lblStatus.Text = "Hazýr.";
            }
        }

        private async void BtnTranslate_Click(object sender, EventArgs e)
        {
            string text = txtInput.Text.Trim();
            if (string.IsNullOrWhiteSpace(text))
            {
                MessageBox.Show("Lütfen çevirmek için bir metin yaz.", "Uyarý",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbFrom.SelectedValue == null || cmbTo.SelectedValue == null)
            {
                MessageBox.Show("Lütfen dilleri seç.", "Uyarý",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string sourceLang = cmbFrom.SelectedValue.ToString();
            string targetLang = cmbTo.SelectedValue.ToString();

            if (sourceLang == targetLang)
            {
                MessageBox.Show("Kaynak ve hedef dil ayný olamaz.", "Uyarý",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(_apiKey))
            {
                MessageBox.Show(
                    $"Google API anahtarý bulunamadý.\n\n" +
                    $"Lütfen Windows ortam deðiþkeni oluþtur:\n{ApiEnvVarName}",
                    "API Anahtarý Eksik",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            try
            {
                lblStatus.Text = "Çeviri yapýlýyor...";
                lblStatus.ForeColor = System.Drawing.Color.Black;
                btnTranslate.Enabled = false;
                txtOutput.Clear();

                string translated = await TranslateWithGoogleAsync(text, sourceLang, targetLang);

                txtOutput.Text = translated;
                lblStatus.Text = "Çeviri tamamlandý.";
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Hata oluþtu.";
                lblStatus.ForeColor = System.Drawing.Color.Red;
                MessageBox.Show("Çeviri sýrasýnda bir hata oluþtu:\n" + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnTranslate.Enabled = true;
            }
        }
        private async Task<string> TranslateWithGoogleAsync(string text, string sourceLang, string targetLang)
        {
            string url = $"{ApiBaseUrl}?key={_apiKey}";

            var requestBody = new
            {
                q = text,
                source = sourceLang,
                target = targetLang,
                format = "text"
            };

            string json = JsonSerializer.Serialize(requestBody);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            HttpResponseMessage response = await httpClient.PostAsync(url, content);

            if (!response.IsSuccessStatusCode)
            {
                string errorBody = await response.Content.ReadAsStringAsync();
                throw new Exception(
                    $"API isteði baþarýsýz. Status Code: {(int)response.StatusCode} ({response.ReasonPhrase})\n" +
                    $"Detay: {errorBody}");
            }

            string responseJson = await response.Content.ReadAsStringAsync();


            using JsonDocument doc = JsonDocument.Parse(responseJson);
            JsonElement root = doc.RootElement;

            if (!root.TryGetProperty("data", out JsonElement dataElement))
                throw new Exception("API yanýtýnda 'data' alaný bulunamadý: " + responseJson);

            if (!dataElement.TryGetProperty("translations", out JsonElement translationsElement))
                throw new Exception("API yanýtýnda 'translations' alaný bulunamadý: " + responseJson);

            if (translationsElement.ValueKind != JsonValueKind.Array || translationsElement.GetArrayLength() == 0)
                throw new Exception("Translations listesi boþ: " + responseJson);

            JsonElement firstTranslation = translationsElement[0];

            if (!firstTranslation.TryGetProperty("translatedText", out JsonElement translatedTextElement))
                throw new Exception("translatedText alaný bulunamadý: " + responseJson);

            string translatedText = translatedTextElement.GetString();

            translatedText = System.Net.WebUtility.HtmlDecode(translatedText);

            return translatedText;
        }
    }
}
