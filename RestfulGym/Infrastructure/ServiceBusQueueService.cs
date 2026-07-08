using System.Text.Json;
using Azure.Messaging.ServiceBus;
using RestfulGym.Domain;

namespace RestfulGym.Infrastructure;

public class ServiceBusQueueService
{
    private readonly ServiceBusClient _client;
    private readonly ServiceBusSender _sender;

    public ServiceBusQueueService(IConfiguration config)
    {
        //get connection string from user secrets
        var connectString = config["ServiceBus:ConnectionString"];
        
        _client= new ServiceBusClient(connectString);
        //set that sending message to just created queue
        _sender = _client.CreateSender("member-checkin-queue");
    }


    public async Task SendCheckInMessageAsync(CheckInRecord record)
    {
        //convert into json
        if (record != null)
        {
            string messageBody = JsonSerializer.Serialize(record);
            var message=new ServiceBusMessage(messageBody);
        
            //send message( very fast, no block)
            await _sender.SendMessageAsync(message);
            Console.WriteLine($"[Service Bus] sucessfully sended a check in message to queue, ID: {record.Id}");
        }
    }
}