using System;
using System.Collections.Generic;
using DeviceSimulator.Interfaces;

namespace DeviceSimulator.Models.Managers
{
    public class NetworkManager
    {
        private bool _isConnected;
        private IHardware? _networkAdapter;

        public bool IsConnected => _isConnected && _networkAdapter != null;

        public event EventHandler<NetworkEventArgs>? OnNetworkStateChanged;

        public NetworkManager()
        {
            _isConnected = false;
            _networkAdapter = null;
        }

        public void SetNetworkAdapter(IHardware adapter)
        {
            _networkAdapter = adapter;
        }

        public void Connect()
        {
            if (_networkAdapter == null)
            {
                OnNetworkStateChanged?.Invoke(this, new NetworkEventArgs(false, "Мережевий адаптер не встановлено"));
                return;
            }

            _isConnected = true;
            OnNetworkStateChanged?.Invoke(this, new NetworkEventArgs(true, "Підключено до мережі"));
        }

        public void Disconnect()
        {
            _isConnected = false;
            OnNetworkStateChanged?.Invoke(this, new NetworkEventArgs(false, "Відключено від мережі"));
        }
    }

    public class NetworkEventArgs : EventArgs
    {
        public bool IsConnected { get; }
        public string Message { get; }

        public NetworkEventArgs(bool isConnected, string message)
        {
            IsConnected = isConnected;
            Message = message;
        }
    }
}
