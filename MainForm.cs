using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CokluDilCevirisi
{
    public partial class MainForm : Form
    {
        private readonly TranslationService _translationService;
        private bool _isTranslating = false;

        public MainForm()
        {
            InitializeComponent();
            _translationService = new TranslationService();
            InitializeLanguages();
        }

        private void InitializeLanguages()
        {
            sourceLanguageComboBox.Items.Clear();
            targetLanguageComboBox.Items.Clear();

            foreach (var lang in LanguageHelper.Languages.Values)
            {
                sourceLanguageComboBox.Items.Add(lang);
                targetLanguageComboBox.Items.Add(lang);
            }

            // Varsayılan diller
            sourceLanguageComboBox.SelectedItem = "Türkçe";
            targetLanguageComboBox.SelectedItem = "İngilizce";
        }

        private async void translateButton_Click(object sender, EventArgs e)
        {
            if (_isTranslating)
                return;

            string sourceText = sourceTextBox.Text.Trim();
            if (string.IsNullOrEmpty(sourceText))
            {
                MessageBox.Show("Lütfen çevrilecek metni girin.", "Uyarı", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string sourceLang = LanguageHelper.GetLanguageCode(sourceLanguageComboBox.SelectedItem?.ToString() ?? "Türkçe");
            string targetLang = LanguageHelper.GetLanguageCode(targetLanguageComboBox.SelectedItem?.ToString() ?? "İngilizce");

            if (sourceLang == targetLang)
            {
                MessageBox.Show("Kaynak ve hedef dil aynı olamaz.", "Uyarı", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _isTranslating = true;
            translateButton.Enabled = false;
            translateButton.Text = "Çevriliyor...";
            targetTextBox.Text = "";
            progressBar.Visible = true;
            progressBar.Style = ProgressBarStyle.Marquee;

            try
            {
                string translatedText = await _translationService.TranslateAsync(sourceText, sourceLang, targetLang);
                targetTextBox.Text = translatedText;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Çeviri sırasında bir hata oluştu: {ex.Message}", "Hata", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _isTranslating = false;
                translateButton.Enabled = true;
                translateButton.Text = "Çevir";
                progressBar.Visible = false;
            }
        }

        private void swapButton_Click(object sender, EventArgs e)
        {
            var sourceLang = sourceLanguageComboBox.SelectedItem;
            var sourceText = sourceTextBox.Text;

            sourceLanguageComboBox.SelectedItem = targetLanguageComboBox.SelectedItem;
            targetLanguageComboBox.SelectedItem = sourceLang;
            sourceTextBox.Text = targetTextBox.Text;
            targetTextBox.Text = sourceText;
        }

        private void clearButton_Click(object sender, EventArgs e)
        {
            sourceTextBox.Clear();
            targetTextBox.Clear();
        }

        private void copyButton_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(targetTextBox.Text))
            {
                Clipboard.SetText(targetTextBox.Text);
                MessageBox.Show("Metin panoya kopyalandı!", "Bilgi", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void sourceTextBox_TextChanged(object sender, EventArgs e)
        {
            // Metin değiştiğinde işlem yapılabilir
        }
    }
}

