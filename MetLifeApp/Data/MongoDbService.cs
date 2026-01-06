using MongoDB.Driver;

namespace MetLifeApp.Data
{
    public class MongoDbService
    {
        private readonly IConfiguration _configuration;
        private readonly IMongoDatabase? _database;
        public MongoDbService(IConfiguration configuration) 
        {
            _configuration = configuration;
            var configurationString = _configuration.GetConnectionString("DbConnection");
            var mongoUrl = MongoUrl.Create(configurationString);
            var mongoClient = new MongoClient(mongoUrl);
            _database = mongoClient.GetDatabase(mongoUrl.DatabaseName);
        }

        public IMongoDatabase? Database => _database;  
    }
}
