using Microsoft.Azure.Cosmos;
using RestfulGym.Domain;

namespace RestfulGym.Infrastructure;


public interface ICheckInService
{
    Task AddCheckInAsync(CheckInRecord record);
    Task<List<CheckInRecord>> GetMemberHistoryAsync(string memberId);
}
public class CosmosCheckInService:ICheckInService
{
    private readonly CosmosClient _cosmosClient;
    private readonly string _databaseName;
    private Container? _container;

    public CosmosCheckInService(CosmosClient cosmosClient, IConfiguration config)
    {
        _cosmosClient = cosmosClient;
        _databaseName = config["CosmosDb:DatabaseName"]??"GymDb";
    }

    //add one json record in Azure cosmosDb
    public async Task AddCheckInAsync(CheckInRecord record)
    {
        var container = await GetContainerAsync();

        //performance key point: must decide the partitionKey when writing
        var partitionKey = new PartitionKey(record.MemberId);
        
        ItemResponse<CheckInRecord> response=await container.CreateItemAsync<CheckInRecord>(
            item:record, 
            partitionKey:partitionKey
            );


        Console.WriteLine(
            $"[CosmosDb] insert check in record successfully, this operation consumed:{response.RequestCharge} RUs");
    }

    //read one member's history data
    public async Task<List<CheckInRecord>> GetMemberHistoryAsync(string memberId)
    {
        var container = await GetContainerAsync();
        
        //use standard SQL grammar
        const string sqlQuery = "SELECT * FROM c WHERE c.memberId = @memberId ORDER BY c.checkInDate DESC";
        var queryDefinition = new QueryDefinition(sqlQuery).WithParameter("@memberId", memberId);
        
        //performance key point: through  passing partition key, only scan the specified memeber's section instead of scall all.
        var queryOptions=new QueryRequestOptions
        {
            PartitionKey = new PartitionKey(memberId)
        };
        
        var results=new List<CheckInRecord>();
        
        using var feedIterator=container.GetItemQueryIterator<CheckInRecord>(queryDefinition, requestOptions:queryOptions);

        while (feedIterator.HasMoreResults)
        {
            FeedResponse<CheckInRecord> response=await feedIterator.ReadNextAsync();
            results.AddRange(response);
            Console.WriteLine($"[CosmosDb]query batch load finished, consuming:{response.RequestCharge} RUs");
        }

        return results;
    }

    private async Task<Container> GetContainerAsync()
    {
        if (_container != null)
            return _container;

        //if database does not exist, then automatically create it in Azure cosmos side
        Database database = await _cosmosClient.CreateDatabaseIfNotExistsAsync(_databaseName);
        
        _container = await database.CreateContainerIfNotExistsAsync(
            id:"CheckIns",
            partitionKeyPath: "/memberId"
            );

        return _container;
    }
    
    
}