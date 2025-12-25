using System;
using System.Collections.Generic;

namespace CokluDilCevirisi
{
    public static class LanguageHelper
    {
        public static Dictionary<string, string> Languages { get; } = new Dictionary<string, string>
        {
            { "auto", "Otomatik Algıla" },
            { "tr", "Türkçe" },
            { "en", "İngilizce" },
            { "es", "İspanyolca" },
            { "fr", "Fransızca" },
            { "de", "Almanca" },
            { "it", "İtalyanca" },
            { "pt", "Portekizce" },
            { "ru", "Rusça" },
            { "ja", "Japonca" },
            { "ko", "Korece" },
            { "zh", "Çince" },
            { "ar", "Arapça" },
            { "hi", "Hintçe" },
            { "nl", "Felemenkçe" },
            { "pl", "Lehçe" },
            { "sv", "İsveççe" },
            { "da", "Danca" },
            { "fi", "Fince" },
            { "no", "Norveççe" },
            { "cs", "Çekçe" },
            { "ro", "Romence" },
            { "hu", "Macarca" },
            { "bg", "Bulgarca" },
            { "el", "Yunanca" },
            { "uk", "Ukraynaca" }
        };

        public static string GetLanguageCode(string languageName)
        {
            foreach (var lang in Languages)
            {
                if (lang.Value == languageName)
                    return lang.Key;
            }
            return "en";
        }

        public static string GetLanguageName(string languageCode)
        {
            return Languages.TryGetValue(languageCode, out var name) ? name : languageCode;
        }
    }
}

