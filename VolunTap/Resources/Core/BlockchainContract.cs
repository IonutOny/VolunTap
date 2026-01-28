using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using System.IO;
namespace VolunTap.Resources.Core;

public static class BlockchainContract
{
    public const string ABI = @"[
  {
    ""anonymous"": false,
    ""inputs"": [
      { ""indexed"": false, ""internalType"": ""string"", ""name"": ""eventId"", ""type"": ""string"" },
      { ""indexed"": false, ""internalType"": ""string"", ""name"": ""title"", ""type"": ""string"" },
      { ""indexed"": false, ""internalType"": ""string"", ""name"": ""description"", ""type"": ""string"" },
      { ""indexed"": false, ""internalType"": ""string"", ""name"": ""location"", ""type"": ""string"" },
      { ""indexed"": false, ""internalType"": ""uint256"", ""name"": ""eventDate"", ""type"": ""uint256"" },
      { ""indexed"": false, ""internalType"": ""uint256"", ""name"": ""eventTime"", ""type"": ""uint256"" },
      { ""indexed"": false, ""internalType"": ""int256"", ""name"": ""memberLimit"", ""type"": ""int256"" },
      { ""indexed"": false, ""internalType"": ""string"", ""name"": ""status"", ""type"": ""string"" },
      { ""indexed"": false, ""internalType"": ""string"", ""name"": ""creatorUsername"", ""type"": ""string"" },
      { ""indexed"": false, ""internalType"": ""uint256"", ""name"": ""timestamp"", ""type"": ""uint256"" }
    ],
    ""name"": ""EventAdded"",
    ""type"": ""event""
  },
  {
    ""anonymous"": false,
    ""inputs"": [
      { ""indexed"": false, ""internalType"": ""string"", ""name"": ""eventId"", ""type"": ""string"" },
      { ""indexed"": false, ""internalType"": ""string"", ""name"": ""changedBy"", ""type"": ""string"" },
      { ""indexed"": false, ""internalType"": ""uint256"", ""name"": ""timestamp"", ""type"": ""uint256"" }
    ],
    ""name"": ""EventModified"",
    ""type"": ""event""
  },
  {
    ""anonymous"": false,
    ""inputs"": [
      { ""indexed"": false, ""internalType"": ""string"", ""name"": ""eventId"", ""type"": ""string"" },
      { ""indexed"": false, ""internalType"": ""string"", ""name"": ""oldStatus"", ""type"": ""string"" },
      { ""indexed"": false, ""internalType"": ""string"", ""name"": ""newStatus"", ""type"": ""string"" },
      { ""indexed"": false, ""internalType"": ""string"", ""name"": ""changedBy"", ""type"": ""string"" },
      { ""indexed"": false, ""internalType"": ""uint256"", ""name"": ""timestamp"", ""type"": ""uint256"" }
    ],
    ""name"": ""EventStatusUpdated"",
    ""type"": ""event""
  },
  {
    ""anonymous"": false,
    ""inputs"": [
      { ""indexed"": false, ""internalType"": ""string"", ""name"": ""eventId"", ""type"": ""string"" },
      { ""indexed"": false, ""internalType"": ""string"", ""name"": ""username"", ""type"": ""string"" },
      { ""indexed"": false, ""internalType"": ""uint256"", ""name"": ""timestamp"", ""type"": ""uint256"" }
    ],
    ""name"": ""UserJoinedEvent"",
    ""type"": ""event""
  },
  {
    ""anonymous"": false,
    ""inputs"": [
      { ""indexed"": false, ""internalType"": ""string"", ""name"": ""eventId"", ""type"": ""string"" },
      { ""indexed"": false, ""internalType"": ""string"", ""name"": ""username"", ""type"": ""string"" },
      { ""indexed"": false, ""internalType"": ""uint256"", ""name"": ""timestamp"", ""type"": ""uint256"" }
    ],
    ""name"": ""UserLeftEvent"",
    ""type"": ""event""
  },
  {
    ""inputs"": [
      { ""internalType"": ""string"", ""name"": """", ""type"": ""string"" }
    ],
    ""name"": ""events"",
    ""outputs"": [
      { ""internalType"": ""string"", ""name"": ""eventId"", ""type"": ""string"" },
      { ""internalType"": ""string"", ""name"": ""title"", ""type"": ""string"" },
      { ""internalType"": ""string"", ""name"": ""description"", ""type"": ""string"" },
      { ""internalType"": ""string"", ""name"": ""location"", ""type"": ""string"" },
      { ""internalType"": ""uint256"", ""name"": ""eventDate"", ""type"": ""uint256"" },
      { ""internalType"": ""uint256"", ""name"": ""eventTime"", ""type"": ""uint256"" },
      { ""internalType"": ""int256"", ""name"": ""memberLimit"", ""type"": ""int256"" },
      { ""internalType"": ""string"", ""name"": ""status"", ""type"": ""string"" },
      { ""internalType"": ""string"", ""name"": ""creatorUsername"", ""type"": ""string"" }
    ],
    ""stateMutability"": ""view"",
    ""type"": ""function"",
    ""constant"": true
  },
  {
    ""inputs"": [
      { ""internalType"": ""string"", ""name"": ""_eventId"", ""type"": ""string"" },
      { ""internalType"": ""string"", ""name"": ""_title"", ""type"": ""string"" },
      { ""internalType"": ""string"", ""name"": ""_description"", ""type"": ""string"" },
      { ""internalType"": ""string"", ""name"": ""_location"", ""type"": ""string"" },
      { ""internalType"": ""uint256"", ""name"": ""_eventDate"", ""type"": ""uint256"" },
      { ""internalType"": ""uint256"", ""name"": ""_eventTime"", ""type"": ""uint256"" },
      { ""internalType"": ""int256"", ""name"": ""_memberLimit"", ""type"": ""int256"" },
      { ""internalType"": ""string"", ""name"": ""_creatorUsername"", ""type"": ""string"" }
    ],
    ""name"": ""addEvent"",
    ""outputs"": [],
    ""stateMutability"": ""nonpayable"",
    ""type"": ""function""
  },
  {
    ""inputs"": [
      { ""internalType"": ""string"", ""name"": ""_eventId"", ""type"": ""string"" },
      { ""internalType"": ""string"", ""name"": ""_title"", ""type"": ""string"" },
      { ""internalType"": ""string"", ""name"": ""_description"", ""type"": ""string"" },
      { ""internalType"": ""string"", ""name"": ""_location"", ""type"": ""string"" },
      { ""internalType"": ""uint256"", ""name"": ""_eventDate"", ""type"": ""uint256"" },
      { ""internalType"": ""uint256"", ""name"": ""_eventTime"", ""type"": ""uint256"" },
      { ""internalType"": ""int256"", ""name"": ""_memberLimit"", ""type"": ""int256"" },
      { ""internalType"": ""string"", ""name"": ""_changedBy"", ""type"": ""string"" }
    ],
    ""name"": ""modifyEvent"",
    ""outputs"": [],
    ""stateMutability"": ""nonpayable"",
    ""type"": ""function""
  },
  {
    ""inputs"": [
      { ""internalType"": ""string"", ""name"": ""_eventId"", ""type"": ""string"" },
      { ""internalType"": ""string"", ""name"": ""_newStatus"", ""type"": ""string"" },
      { ""internalType"": ""string"", ""name"": ""_changedBy"", ""type"": ""string"" }
    ],
    ""name"": ""updateEventStatus"",
    ""outputs"": [],
    ""stateMutability"": ""nonpayable"",
    ""type"": ""function""
  },
  {
    ""inputs"": [
      { ""internalType"": ""string"", ""name"": ""_eventId"", ""type"": ""string"" },
      { ""internalType"": ""string"", ""name"": ""_username"", ""type"": ""string"" }
    ],
    ""name"": ""logUserJoin"",
    ""outputs"": [],
    ""stateMutability"": ""nonpayable"",
    ""type"": ""function""
  },
  {
    ""inputs"": [
      { ""internalType"": ""string"", ""name"": ""_eventId"", ""type"": ""string"" },
      { ""internalType"": ""string"", ""name"": ""_username"", ""type"": ""string"" }
    ],
    ""name"": ""logUserLeave"",
    ""outputs"": [],
    ""stateMutability"": ""nonpayable"",
    ""type"": ""function""
  },
  {
    ""inputs"": [
      { ""internalType"": ""string"", ""name"": ""_eventId"", ""type"": ""string"" }
    ],
    ""name"": ""getEvent"",
    ""outputs"": [
      {
        ""components"": [
          { ""internalType"": ""string"", ""name"": ""eventId"", ""type"": ""string"" },
          { ""internalType"": ""string"", ""name"": ""title"", ""type"": ""string"" },
          { ""internalType"": ""string"", ""name"": ""description"", ""type"": ""string"" },
          { ""internalType"": ""string"", ""name"": ""location"", ""type"": ""string"" },
          { ""internalType"": ""uint256"", ""name"": ""eventDate"", ""type"": ""uint256"" },
          { ""internalType"": ""uint256"", ""name"": ""eventTime"", ""type"": ""uint256"" },
          { ""internalType"": ""int256"", ""name"": ""memberLimit"", ""type"": ""int256"" },
          { ""internalType"": ""string"", ""name"": ""status"", ""type"": ""string"" },
          { ""internalType"": ""string"", ""name"": ""creatorUsername"", ""type"": ""string"" }
        ],
        ""internalType"": ""struct EventContract.Event"",
        ""name"": """",
        ""type"": ""tuple""
      }
    ],
    ""stateMutability"": ""view"",
    ""type"": ""function"",
    ""constant"": true
  }
]
";
}


