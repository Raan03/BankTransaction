using Bank.Notification.Api.Application.Database;
using Bank.Notification.Api.Domain.Entities;
using Microsoft.Azure.Cosmos;

namespace Bank.Notification.Api.Persistence.Database
{
    public class DatabaseService : IDatabaseService
    {
        private readonly CosmosClient _cosmosClient;
        private readonly Container _container;
        private readonly string databaseName;
        private readonly string containerName;

        public DatabaseService(IConfiguration configuration)
        {
            string connectionstring = configuration.GetConnectionString("NotificationsDb") ?? throw new InvalidDataException("Notifications Connection string not set.");
            databaseName = configuration.GetSection("CosmosDb").GetValue<string>("Database") ?? throw new InvalidDataException("Notifications Db name not set.");
            containerName = configuration.GetSection("CosmosDb").GetValue<string>("Container") ?? throw new InvalidDataException("Notifications container name not set.");

            _cosmosClient = new CosmosClient(connectionstring, new CosmosClientOptions
            {
                HttpClientFactory = () =>
                {
                    HttpMessageHandler httpMessageHandler = new HttpClientHandler
                    {
                        //ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
                        ServerCertificateCustomValidationCallback = (req, cert, chain, errors) => true
                    };
                    return new HttpClient(httpMessageHandler);
                }   
            });
            _container = _cosmosClient.GetContainer(databaseName, containerName);
        }

        public async Task<bool> AddAsync(NotificationEntity entity)
        {
            entity.Id = Guid.NewGuid().ToString();
            entity.NotificationDate = DateTime.UtcNow;

            var response = await _container.CreateItemAsync(entity, new PartitionKey(entity.CorrelationId));

            if (response.StatusCode == System.Net.HttpStatusCode.Created)
            {
                return true;
            }

            return false;
        }

        public async Task<List<NotificationEntity>> GetAllAsync()
        {
            var query = _container.GetItemQueryIterator<NotificationEntity>("select * from c");
            var list = new List<NotificationEntity>();

            while (query.HasMoreResults)
            {
                var response = await query.ReadNextAsync();
                list.AddRange(response);
            }

            return list;
        }

        public void EnsureDatabaseExists()
        {
            _cosmosClient.CreateDatabaseIfNotExistsAsync(databaseName);
            _cosmosClient.GetDatabase(databaseName).CreateContainerIfNotExistsAsync(new ContainerProperties { Id = containerName, PartitionKeyPath = "/correlationId" });
        }
    }
}
