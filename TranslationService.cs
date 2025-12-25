using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace CokluDilCevirisi
{
    public class TranslationService
    {
        private readonly HttpClient _httpClient;
        private const string LibreTranslateApiUrl = "https://libretranslate.de/translate";
        private const string MyMemoryApiUrl = "https://api.mymemory.translated.net/get";

        public TranslationService()
        {
            _httpClient = new HttpClient();
            _httpClient.Timeout = TimeSpan.FromSeconds(30);
            _httpClient.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0");
        }

        public async Task<string> TranslateAsync(string text, string sourceLang, string targetLang)
        {
            if (string.IsNullOrWhiteSpace(text))
                return string.Empty;

            // "auto" dil kodunu kaldır - otomatik algılama için boş string kullan
            if (sourceLang == "auto")
                sourceLang = "";

            // Önce LibreTranslate'ı dene (daha kaliteli)
            string result = await TryLibreTranslate(text, sourceLang, targetLang);
            if (!string.IsNullOrEmpty(result) && !result.StartsWith("Hata:") && !result.StartsWith("API hatası"))
            {
                return result;
            }

            // LibreTranslate başarısız olursa MyMemory'e geç
            result = await TryMyMemory(text, sourceLang, targetLang);
            return result;
        }

        private async Task<string> TryLibreTranslate(string text, string sourceLang, string targetLang)
        {
            try
            {
                // LibreTranslate için dil kodlarını kontrol et
                // Eğer sourceLang boşsa otomatik algılama yap
                var requestBody = new Dictionary<string, object>
                {
                    { "q", text },
                    { "target", targetLang }
                };

                // Eğer sourceLang boş değilse ve "auto" değilse ekle
                if (!string.IsNullOrEmpty(sourceLang) && sourceLang != "auto")
                {
                    requestBody["source"] = sourceLang;
                }

                var json = JsonConvert.SerializeObject(requestBody);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/json");

                var response = await _httpClient.PostAsync(LibreTranslateApiUrl, content);
                
                if (response.IsSuccessStatusCode)
                {
                    var responseContent = await response.Content.ReadAsStringAsync();
                    var result = JsonConvert.DeserializeObject<LibreTranslateResponse>(responseContent);
                    
                    if (!string.IsNullOrEmpty(result?.TranslatedText))
                    {
                        // Çeviri sonucunu temizle
                        string translated = result.TranslatedText.Trim();
                        // Eğer çeviri çok kısa veya aynıysa, geçersiz say
                        if (translated.Length > 0 && translated != text)
                        {
                            return translated;
                        }
                    }
                }
                else
                {
                    // Hata durumunda log tut (debug için)
                    var errorContent = await response.Content.ReadAsStringAsync();
                    System.Diagnostics.Debug.WriteLine($"LibreTranslate Error: {response.StatusCode} - {errorContent}");
                }
            }
            catch (Exception ex)
            {
                // Debug için log tut
                System.Diagnostics.Debug.WriteLine($"LibreTranslate Exception: {ex.Message}");
            }

            return string.Empty;
        }

        private async Task<string> TryMyMemory(string text, string sourceLang, string targetLang)
        {
            try
            {
                // MyMemory API "auto" desteklemiyor, boşsa veya "auto" ise "en" kullan
                if (string.IsNullOrEmpty(sourceLang) || sourceLang == "auto")
                    sourceLang = "en";

                // Aynı dil kontrolü
                if (sourceLang == targetLang)
                {
                    return "Kaynak ve hedef dil aynı olamaz.";
                }

                string url = $"{MyMemoryApiUrl}?q={Uri.EscapeDataString(text)}&langpair={sourceLang}|{targetLang}";
                
                var response = await _httpClient.GetAsync(url);
                
                if (response.IsSuccessStatusCode)
                {
                    var responseContent = await response.Content.ReadAsStringAsync();
                    var result = JsonConvert.DeserializeObject<MyMemoryResponse>(responseContent);

                    if (result?.ResponseStatus == 200 && !string.IsNullOrEmpty(result?.ResponseData?.TranslatedText))
                    {
                        // MyMemory bazen HTML entity'ler döndürüyor, temizle
                        string translated = result.ResponseData.TranslatedText;
                        translated = System.Net.WebUtility.HtmlDecode(translated);
                        translated = translated.Trim();
                        
                        // Çeviri kalitesi kontrolü - eğer çeviri çok kısa veya aynıysa geçersiz say
                        if (translated.Length > 0 && translated.ToLower() != text.ToLower())
                        {
                            return translated;
                        }
                    }
                    else if (result?.ResponseStatus == 429)
                    {
                        return "API limiti aşıldı. Lütfen birkaç saniye sonra tekrar deneyin.";
                    }
                    else if (result?.ResponseStatus == 403)
                    {
                        return "API erişimi reddedildi. Lütfen daha sonra tekrar deneyin.";
                    }
                }
            }
            catch (HttpRequestException ex)
            {
                return $"Ağ hatası: {ex.Message}\n\nİnternet bağlantınızı kontrol edin.";
            }
            catch (TaskCanceledException)
            {
                return "İstek zaman aşımına uğradı. Lütfen tekrar deneyin.";
            }
            catch (Exception ex)
            {
                return $"Hata: {ex.Message}";
            }

            return "Çeviri başarısız oldu. Lütfen tekrar deneyin.";
        }

        private class LibreTranslateResponse
        {
            [JsonProperty("translatedText")]
            public string TranslatedText { get; set; }
        }

        private class MyMemoryResponse
        {
            [JsonProperty("responseData")]
            public TranslationData ResponseData { get; set; }

            [JsonProperty("responseStatus")]
            public int ResponseStatus { get; set; }
        }

        private class TranslationData
        {
            [JsonProperty("translatedText")]
            public string TranslatedText { get; set; }
        }
    }
}

