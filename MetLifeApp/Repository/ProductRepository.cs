using MetLifeApp.Entities;
using MongoDB.Driver;

namespace MetLifeApp.Repository
{
    public class ProductRepository
    {
        private readonly IMongoCollection<Product> _collection;

        public ProductRepository(IMongoDatabase database)
        {
            _collection = database.GetCollection<Product>("Products");
        }

        public async Task InsertAsync(Product product)
        {
            await _collection.InsertOneAsync(product);
        }
    }
}
