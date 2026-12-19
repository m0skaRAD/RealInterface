using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace RealInterface
{
    internal interface IRemoteControl
    {
         void TurnOn();
         void TurnOff();
         void SetChannel(int channel);

    }

    internal class TV: IRemoteControl
    {
        public bool _isTurnedOn = false;
        public int _channel;
        public void TurnOn()
        {
            Console.WriteLine("Turned on a TV");
            _isTurnedOn = true;
        }
        public void TurnOff()
        {
            Console.WriteLine("Turned off a TV");
            _isTurnedOn = false;
        }
        public void SetChannel(int channel)
        {
            Console.WriteLine($"Changed TV chanel to {channel}");
            _channel = channel;
        }
    }
    internal class Radio: IRemoteControl
    {
        public bool _isTurnedOn = false;
        public int _channel;
        public void TurnOn()
        {
            Console.WriteLine("Turned on a radio");
            _isTurnedOn = true;
        }
        public void TurnOff()
        {
            Console.WriteLine("Turned off a radio");
            _isTurnedOn = false;
        }
        public void SetChannel(int channel)
        {
            Console.WriteLine($"Changed radio chanel to {channel}");
            _channel = channel;
        }
    }
}
