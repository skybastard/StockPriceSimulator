using System;
using System.Timers;

namespace StockPriceSimulator
{
    internal class Program
    {

        private static System.Timers.Timer myTimer = new System.Timers.Timer(3000);
        private static Queue<decimal> initialPriceHistory; //= new Queue<decimal>(new[] { 0.0m, 0.0m, 0.0m, 0.0m, 0.0m, 0.0m, 0.0m, 0.0m, 0.0m, 0.0m, });
        
       static List<Stock> stocks = new List<Stock>() { // put stock obj into list ot iterate and make changes
            new Stock("AAPL", 238.99m, initialPriceHistory),
            new Stock("MFT", 510.02m, initialPriceHistory),
            new Stock("GOOGL", 249.03m, initialPriceHistory),
            new Stock("TSLA", 425.86m, initialPriceHistory),
            new Stock("AMZN", 231.86m, initialPriceHistory)
        };

    
        // dummy change to check commnit messages
        
        
        static async Task Main(string[] args)
        {
            using var cts = new CancellationTokenSource(); // cancellation token to stop the price update
            var backgroundTask = Task.Run(() => SimulatePrices(cts.Token)); // run on different thread than main

            Console.WriteLine("Press ENTER to stop...");
            Console.ReadLine();

            cts.Cancel();
            await backgroundTask;
        }

        private static async Task SimulatePrices(CancellationToken token)
        {
            while (!token.IsCancellationRequested)
            {
                foreach (var stock in stocks)
                {
                    var currentPrice = stock.CurrentPrice;
                    var newPrice = PriceLogic.ChangePrice(currentPrice);
                    stock.UpdatePrice(newPrice);
                    Console.WriteLine($"{stock.Name} old price: {Math.Round(currentPrice, 2)}" +
                        $"  new price: {Math.Round(newPrice, 2)} " +
                        $"history: {string.Join(", ", stock.GetHistory().Select(h => h.Price))}"); //  select h to only print prices not timestamp
                }
                Console.WriteLine("--------------------");

                try
                {
                    await Task.Delay(TimeSpan.FromSeconds(5), token);
                }
                catch (TaskCanceledException)
                {
                    // Exit loop gracefully
                    break;
                }

            }

        }

    }
}
