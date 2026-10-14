using AdapterDesignPattern;

var analyticsLibrary = new JsonAnalyticsLibrary();
IStockAnalyzer adapter = new XmlToJsonAdapter(analyticsLibrary);

var app = new StockMonitoringApp(adapter);

app.Run();
