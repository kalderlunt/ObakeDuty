using System;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using Unity.Services.Authentication;
using Unity.Services.Core;
using Unity.Services.Core.Environments;
using Unity.Services.Relay;
using Unity.Services.Relay.Models;
using UnityEngine;

namespace ObakeDuty.Network
{
    public class ODLogger : MonoBehaviour
    {
        async void Start()
        {
            try
            {
                if (UnityServices.State != ServicesInitializationState.Initialized)
                    await UnityServices.InitializeAsync();

                if (!AuthenticationService.Instance.IsSignedIn)
                    await AuthenticationService.Instance.SignInAnonymouslyAsync();
                
                var alloc = await RelayService.Instance.CreateAllocationAsync(maxConnections: 10);
                var joinCode = await RelayService.Instance.GetJoinCodeAsync(alloc.AllocationId);
                
                Console.WriteLine($"JOIN_CODE:{joinCode}");
            }
            catch (Exception e)
            {
                Console.WriteLine("[ERR] " + e);
            }
        }
    }
} 