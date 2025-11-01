using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeepLForPoor
{
    public class Translations
    {
        public string? text { get; set; }
        public string? detected_language { get; set; }

    }

    public class TranslationsResponce
    {
        public List<Translations>? translations { get; set; }
    }
}
