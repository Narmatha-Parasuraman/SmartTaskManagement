using Microsoft.Azure.Cosmos;
using SmartTaskManagement.Models;


namespace SmartTaskManagement.Services
{
    public class CosmosTaskService
    {
        private readonly Container _container;

        public CosmosTaskService(IConfiguration configuration)
        {
            var client = new CosmosClient(
                configuration["CosmosDb:AccountEndpoint"],
                configuration["CosmosDb:AccountKey"]);

            var database = client.GetDatabase(
                configuration["CosmosDb:DatabaseName"]);

            _container = database.GetContainer(
                configuration["CosmosDb:ContainerName"]);
        }

        public async Task CreateTaskAsync(TaskItem task)
        {
            await _container.CreateItemAsync(
                task,
                new PartitionKey(task.userId));
        }

        public async Task<TaskItem?> GetTaskByIdAsync(string id, string userId)
        {
            try
            {
                ItemResponse<TaskItem> response = await _container.ReadItemAsync<TaskItem>(
                    id,
                    new PartitionKey(userId)
                );

                return response.Resource;
            }
            catch (CosmosException ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                return null;
            }
        }

        //public async Task<List<TaskItem>> GetTasksAsync(string userId,string searchText,string status)
        //{
        //    var query = new QueryDefinition(
        //        "SELECT * FROM c WHERE c.userId = @userId AND c.isDeleted = false")
        //        .WithParameter("@userId", userId);


        //    var iterator = _container.GetItemQueryIterator<TaskItem>(query);

        //    List<TaskItem> tasks = new();

        //    while (iterator.HasMoreResults)
        //    {
        //        var response = await iterator.ReadNextAsync();
        //        tasks.AddRange(response);
        //    }

        //    return tasks;
        //}

        public async Task<List<TaskItem>> GetTasksAsync(string userId)
        {
            return await GetTasksAsync(userId, "", "");
        }

        public async Task<List<TaskItem>> GetTasksAsync(
    string userId,
    string searchText,
    string status)
        {
            string query =
                "SELECT * FROM c " +
                "WHERE c.userId = @userId " +
                "AND c.isDeleted = false";

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                query += " AND CONTAINS(c.title, @searchText, true)";
            }

            if (!string.IsNullOrWhiteSpace(status))
            {
                query += " AND c.status = @status";
            }

            QueryDefinition queryDefinition =
                new QueryDefinition(query)
                    .WithParameter("@userId", userId);

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                queryDefinition =
                    queryDefinition.WithParameter("@searchText", searchText);
            }

            if (!string.IsNullOrWhiteSpace(status))
            {
                queryDefinition =
                    queryDefinition.WithParameter("@status", status);
            }

            List<TaskItem> results = new();

            using FeedIterator<TaskItem> iterator =
                _container.GetItemQueryIterator<TaskItem>(queryDefinition);

            while (iterator.HasMoreResults)
            {
                FeedResponse<TaskItem> response =
                    await iterator.ReadNextAsync();

                results.AddRange(response);
            }

            return results;
        }

        public async Task UpdateTaskAsync(TaskItem task)
        {
            await _container.UpsertItemAsync(task, new PartitionKey(task.userId));
        }

        public async Task DeleteTaskAsync(TaskItem task)
        {
            task.isDeleted = true;

            await _container.UpsertItemAsync(task, new PartitionKey(task.userId));
        }
    }
}