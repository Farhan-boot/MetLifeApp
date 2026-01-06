using MetLifeApp.Entities;
using System.Collections.Concurrent;

namespace MetLifeApp.Concurrent
{
    public static class ProductQueue
    {
        public static ConcurrentQueue<Product> Queue = new();
    }
}
