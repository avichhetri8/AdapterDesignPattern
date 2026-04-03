namespace AdapterDesignPattern
{
    public class StockMonitoringApp
    {
        private readonly IStockAnalyzer _analyzer;

        public StockMonitoringApp(IStockAnalyzer analyzer)
        {
            _analyzer = analyzer;
        }

        public void Run()
        {
            string xmlData = @"<Stock>
                            <Symbol>AAPL</Symbol>
                            <Price>189.34</Price>
                           </Stock>";

            // The app just does its job, completely decoupled from the vendor library
            _analyzer.Analyze(xmlData);
        }
    }
}
