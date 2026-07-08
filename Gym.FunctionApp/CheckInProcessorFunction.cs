using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace Gym.FunctionApp;

public class CheckInProcessorFunction
{
    private readonly ILogger<CheckInProcessorFunction> _logger;
    
    public CheckInProcessorFunction(ILogger<CheckInProcessorFunction> logger)
    {
        _logger = logger;
    }

    [Function("ProcessGymCheckIn")]
    //key point: when message enter the queue, Azure will awake this Function automatically
    [CosmosDBOutput(
        databaseName: "GymDb",
        containerName: "CheckIns",
        Connection="CosmosDBConnection")]// automatically output to CosmosDB
    public object Run(
        [ServiceBusTrigger("member-checkin-queue", Connection="ServiceBusConnection")]string myQueueItem)
    {
        _logger.LogInformation($"[Functions] 接收到 Service Bus 消息: {myQueueItem}");

        // 这里就是魔法所在：Function 从队列里拿到 JSON 字符串后，
        // 我们可以直接把它作为 object 返回，绑定的 CosmosDBOutput 会自动把它沉淀进 Cosmos DB！
        // magic: Function get JSON from queue
        // we can directly return it as an object, binded CosmosDBOutput will automatically insert it into Cosmos DB
        return myQueueItem;
    }
}