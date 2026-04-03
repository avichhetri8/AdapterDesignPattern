using System.Text.Json;
using System.Xml.Linq;

namespace AdapterDesignPattern
{
    public class XmlToJsonAdapter : IStockAnalyzer
    {
        private readonly JsonAnalyticsLibrary _library;

        public XmlToJsonAdapter(JsonAnalyticsLibrary library)
        {
            _library = library;
        }

        public void Analyze(string xmlData)
        {
            // Intercept the call and translate the data format
            var json = ConvertXmlToJson(xmlData);

            // Pass the translated data to the third-party library
            _library.ProcessJson(json);
        }

        // A little private helper to do the dirty work
        private string ConvertXmlToJson(string xml)
        {
            var doc = XDocument.Parse(xml);
            var stock = new
            {
                Symbol = doc.Root.Element("Symbol")?.Value,
                Price = doc.Root.Element("Price")?.Value
            };

            return JsonSerializer.Serialize(stock);
        }
    }
}
