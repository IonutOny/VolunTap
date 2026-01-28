using Nethereum.Web3;
using Nethereum.Web3.Accounts;
using Nethereum.Contracts;
using Nethereum.Hex.HexTypes;
using System;
using System.Threading.Tasks;
using Nethereum.ABI.Model;
using Nethereum.ABI.FunctionEncoding.Attributes;
using System.Diagnostics;
using VolunTap.Resources.Core;
using Nethereum.RPC.Eth.DTOs;
using System.Numerics;

public class BlockchainService
{
    private readonly Web3 _web3;
    private readonly string _contractAddress;
    private readonly string _accountAddress;

    public BlockchainService(string rpcUrl, string contractAddress, string accountAddress)
    {
        _web3 = new Web3(rpcUrl); // Conectare la reteaua blockchain
        _contractAddress = contractAddress;
        _accountAddress = accountAddress;
    }

    // Functia pentru adaugarea unui eveniment pe blockchain
    public async Task<string> AddEventToBlockchainAsync(
        string eventId,
        string title,
        string description,
        string location,
        uint eventDate,
        uint eventTime,
        int memberLimit,
        string creatorUsername)
    {
        // Se obtine contractul si functia de adaugare in blockchain a evenimentului
        var contract = _web3.Eth.GetContract(BlockchainContract.ABI, _contractAddress);
        var function = contract.GetFunction("addEvent");

        // Estimeaza gazul necesar pentru tranzactie
        var gasEstimate = await function.EstimateGasAsync(
            _accountAddress, null, null,
            eventId,
            title,
            description,
            location,
            eventDate,
            eventTime,
            memberLimit,
            creatorUsername
        );

        // Trimite tranzactia pe blockchain
        var txHash = await function.SendTransactionAsync(
            _accountAddress,
            new HexBigInteger(gasEstimate.Value),
            null,
            new object[]
            {
                eventId,
                title,
                description,
                location,
                eventDate,
                eventTime,
                memberLimit,
                creatorUsername
            });

        return txHash; // Returneaza hash-ul tranzactiei
    }

    public async Task<List<string>> GetEventHistoryAsync(string eventId)
    {
        var contract = _web3.Eth.GetContract(BlockchainContract.ABI, _contractAddress);
        var history = new List<(string Message, DateTime Date)>();

        // EventAdded
        var eventAdded = contract.GetEvent("EventAdded");
        var addedFilter = eventAdded.CreateFilterInput(BlockParameter.CreateEarliest(), BlockParameter.CreateLatest());
        var addedLogs = await eventAdded.GetAllChangesAsync<AddEventLog>(addedFilter);
        foreach (var log in addedLogs)
        {
            if (log.Event.eventId.Trim() == eventId.Trim())
            {
                var date = DateTimeOffset.FromUnixTimeSeconds(log.Event.timestamp).LocalDateTime;
                history.Add(($"{log.Event.creatorUsername} a creat evenimentul. {date:g}", date));
            }
        }

        // EventStatusUpdated
        var statusUpdated = contract.GetEvent("EventStatusUpdated");
        var statusFilter = statusUpdated.CreateFilterInput(BlockParameter.CreateEarliest(), BlockParameter.CreateLatest());
        var statusLogs = await statusUpdated.GetAllChangesAsync<StatusUpdateLog>(statusFilter);
        foreach (var log in statusLogs)
        {
            if (log.Event.eventId.Trim() == eventId.Trim())
            {
                var date = DateTimeOffset.FromUnixTimeSeconds(log.Event.timestamp).LocalDateTime;
                history.Add(($"{log.Event.changedBy} a schimbat statusul in '{log.Event.newStatus}'. {date:g}", date));
            }
        }

        // EventModified
        var modified = contract.GetEvent("EventModified");
        var modifiedFilter = modified.CreateFilterInput(BlockParameter.CreateEarliest(), BlockParameter.CreateLatest());
        var modifiedLogs = await modified.GetAllChangesAsync<ModifyEventLog>(modifiedFilter);
        foreach (var log in modifiedLogs)
        {
            if (log.Event.eventId.Trim() == eventId.Trim())
            {
                var date = DateTimeOffset.FromUnixTimeSeconds(log.Event.timestamp).LocalDateTime;
                history.Add(($"{log.Event.changedBy} a modificat datele evenimentului. {date:g}", date));
            }
        }

        // UserJoinedEvent
        var userJoined = contract.GetEvent("UserJoinedEvent");
        var userJoinedFilter = userJoined.CreateFilterInput(BlockParameter.CreateEarliest(), BlockParameter.CreateLatest());
        var userJoinedLogs = await userJoined.GetAllChangesAsync<UserJoinedLog>(userJoinedFilter);
        foreach (var log in userJoinedLogs)
        {
            if (log.Event.eventId.Trim() == eventId.Trim())
            {
                var date = DateTimeOffset.FromUnixTimeSeconds(log.Event.timestamp).LocalDateTime;
                history.Add(($"{log.Event.username} s-a inscris la eveniment. {date:g}", date));
            }
        }

        // UserLeftEvent
        var userLeft = contract.GetEvent("UserLeftEvent");
        var userLeftFilter = userLeft.CreateFilterInput(BlockParameter.CreateEarliest(), BlockParameter.CreateLatest());
        var userLeftLogs = await userLeft.GetAllChangesAsync<UserLeftLog>(userLeftFilter);

        foreach (var log in userLeftLogs)
        {
            if (log.Event.eventId.Trim() == eventId.Trim())
            {
                var date = DateTimeOffset.FromUnixTimeSeconds(log.Event.timestamp).LocalDateTime;
                history.Add(($"{log.Event.username} a iesit din eveniment. {date:g}", date));
            }
        }


        // Sorteaza dupa data
        var sortedHistory = history.OrderBy(h => h.Date).ToList();

        // Returneaza doar mesajele text
        return sortedHistory.Select(h => h.Message).ToList();
    }



    public async Task<string> UpdateEventStatusOnBlockchainAsync(string eventId, string newStatus, string changedBy)
    {
        var contract = _web3.Eth.GetContract(BlockchainContract.ABI, _contractAddress);
        var function = contract.GetFunction("updateEventStatus");

        var gas = await function.EstimateGasAsync(_accountAddress, null, null, eventId, newStatus, changedBy);

        var txHash = await function.SendTransactionAsync(
            _accountAddress,
            new HexBigInteger(gas.Value),
            null,
            new object[] { eventId, newStatus, changedBy }
        );

        return txHash;
    }

    public async Task<string> ModifyEventOnBlockchainAsync(
    string eventId,
    string title,
    string description,
    string location,
    uint eventDate,
    uint eventTime,
    int memberLimit,
    string changedBy)
    {
        var contract = _web3.Eth.GetContract(BlockchainContract.ABI, _contractAddress);
        var function = contract.GetFunction("modifyEvent");

        var gasEstimate = await function.EstimateGasAsync(
            _accountAddress, null, null,
            eventId, title, description, location, eventDate, eventTime, memberLimit, changedBy
        );

        var txHash = await function.SendTransactionAsync(
            _accountAddress,
            new HexBigInteger(gasEstimate.Value),
            null,
            new object[]
            {
            eventId, title, description, location, eventDate, eventTime, memberLimit, changedBy
            });

        return txHash;
    }

    public async Task<string> LogUserJoinAsync(string eventId, string username)
    {
        var contract = _web3.Eth.GetContract(BlockchainContract.ABI, _contractAddress);
        var function = contract.GetFunction("logUserJoin");

        // Estimează gazul necesar
        var gasEstimate = await function.EstimateGasAsync(_accountAddress, null, null, eventId, username);

        // Trimite tranzacția
        var txHash = await function.SendTransactionAsync(
            _accountAddress,
            new HexBigInteger(gasEstimate.Value),
            null,
            new object[] { eventId, username }
        );


        return txHash;
    }

    public async Task<string> LogUserLeaveAsync(string eventId, string username)
    {
        var contract = _web3.Eth.GetContract(BlockchainContract.ABI, _contractAddress);
        var function = contract.GetFunction("logUserLeave");

        var gasEstimate = await function.EstimateGasAsync(_accountAddress, null, null, eventId, username);

        var txHash = await function.SendTransactionAsync(
            _accountAddress,
            new HexBigInteger(gasEstimate.Value),
            null,
            new object[] { eventId, username }
        );

        return txHash;
    }

}

[Event("EventAdded")]
public class AddEventLog : IEventDTO
{
    [Parameter("string", "eventId", 1, false)]
    public string eventId { get; set; }

    [Parameter("string", "title", 2, false)]
    public string title { get; set; }

    [Parameter("string", "description", 3, false)]
    public string description { get; set; }

    [Parameter("string", "location", 4, false)]
    public string location { get; set; }

    [Parameter("uint256", "eventDate", 5, false)]
    public BigInteger eventDate { get; set; }

    [Parameter("uint256", "eventTime", 6, false)]
    public BigInteger eventTime { get; set; }

    [Parameter("int256", "memberLimit", 7, false)]
    public BigInteger memberLimit { get; set; }

    [Parameter("string", "status", 8, false)]
    public string status { get; set; }

    [Parameter("string", "creatorUsername", 9, false)]
    public string creatorUsername { get; set; }

    [Parameter("uint256", "timestamp", 10, false)]
    public long timestamp { get; set; }
}

[Event("EventStatusUpdated")]
public class StatusUpdateLog : IEventDTO
{
    [Parameter("string", "eventId", 1, false)]
    public string eventId { get; set; }

    [Parameter("string", "oldStatus", 2, false)]
    public string oldStatus { get; set; }

    [Parameter("string", "newStatus", 3, false)]
    public string newStatus { get; set; }

    [Parameter("string", "changedBy", 4, false)]
    public string changedBy { get; set; }

    [Parameter("uint256", "timestamp", 5, false)]
    public long timestamp { get; set; }
}

[Event("EventModified")]
public class ModifyEventLog : IEventDTO
{
    [Parameter("string", "eventId", 1, false)]
    public string eventId { get; set; }

    [Parameter("string", "changedBy", 2, false)]
    public string changedBy { get; set; }

    [Parameter("uint256", "timestamp", 3, false)]
    public long timestamp { get; set; }
}

[Event("UserJoinedEvent")]
public class UserJoinedLog : IEventDTO
{
    [Parameter("string", "eventId", 1, false)]
    public string eventId { get; set; }

    [Parameter("string", "username", 2, false)]
    public string username { get; set; }

    [Parameter("uint256", "timestamp", 3, false)]
    public long timestamp { get; set; }
}


[Event("UserLeftEvent")]
public class UserLeftLog : IEventDTO
{
    [Parameter("string", "eventId", 1, false)]
    public string eventId { get; set; }

    [Parameter("string", "username", 2, false)]
    public string username { get; set; }

    [Parameter("uint256", "timestamp", 3, false)]
    public long timestamp { get; set; }
}
