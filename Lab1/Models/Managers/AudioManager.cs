using System;
using System.Collections.Generic;
using DeviceSimulator.Interfaces;

namespace DeviceSimulator.Models.Managers
{
    public class AudioManager
    {
        private IAudioDevice? _audioDevice;

        public bool HasAudio => _audioDevice != null;

        public event EventHandler<AudioEventArgs>? OnAudioDeviceConnected;
        public event EventHandler<AudioEventArgs>? OnAudioDeviceDisconnected;

        public void ConnectAudio(IAudioDevice audioDevice)
        {
            if (audioDevice == null) return;

            _audioDevice = audioDevice;
            OnAudioDeviceConnected?.Invoke(this, new AudioEventArgs(_audioDevice.Name, true));
        }

        public void DisconnectAudio()
        {
            if (_audioDevice == null) return;

            var deviceName = _audioDevice.Name;
            _audioDevice = null;
            OnAudioDeviceDisconnected?.Invoke(this, new AudioEventArgs(deviceName, false));
        }
    }

    public class AudioEventArgs : EventArgs
    {
        public string AudioDeviceName { get; }
        public bool IsConnected { get; }

        public AudioEventArgs(string audioDeviceName, bool isConnected)
        {
            AudioDeviceName = audioDeviceName;
            IsConnected = isConnected;
        }
    }
}
