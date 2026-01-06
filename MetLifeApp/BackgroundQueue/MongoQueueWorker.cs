using MetLifeApp.Concurrent;
using MetLifeApp.Repository;

namespace MetLifeApp.BackgroundQueue
{
    public class MongoQueueWorker : BackgroundService
    {
        private readonly ProductRepository _repo;

        public MongoQueueWorker(ProductRepository repo)
        {
            _repo = repo;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                while (ProductQueue.Queue.TryDequeue(out var product))
                {
                    try
                    {
                        await _repo.InsertAsync(product);
                    }
                    catch
                    {
                        ProductQueue.Queue.Enqueue(product);
                        break;
                    }
                }

                await Task.Delay(3000, stoppingToken);
            }
        }
    }
}
