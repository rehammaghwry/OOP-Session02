using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace oop_session02
{
    internal class DeliveryCenter
    {



        private string CenterName;
        private Shipment[] _shipments;
        public DeliveryCenter()
        {
            _shipments = new Shipment[20];
        }
        public DeliveryCenter(string centername)
        {
            CenterName = centername;
        }

        public Shipment this[int index]
        {
            get
            {
                if (index >= 0 && index < _shipments.Length)
                { return _shipments[index]; }
                return default;
                ;
            }
            set
            {
                if (index >= 0 && index < _shipments.Length)
                {
                    _shipments[index] = value;
                }
                ;


            }

        }
        public Shipment this[string trackingCode]
        {
            get
            {
                for (int i = 0; i < _shipments.Length; i++)
                {
                    if (_shipments[i].trackingCode == trackingCode)
                    {
                        return _shipments[i];
                    }
                }

                return default;
            }
        }
        public bool AddShipment(Shipment shipment)
        {
            for (int i = 0; _shipments.Length < 10; i++)
            {
                if (_shipments[i].trackingCode == null)
                {
                    _shipments[i] = shipment;
                }

            }
            return false;



        }

        public bool RemoveShipment(Shipment shipment)
        {
            for (int i = 0; i < _shipments.Length; i++)
            {
                if (_shipments[i].trackingCode == shipment.trackingCode)
                {
                    _shipments[i] = null;
                    return true;
                }
            }
            return false;


        }


        public void PrintAllShipments()
        {
            for (int i = 0; i < _shipments.Length; i++)
            {
                if (_shipments[i] != null)
                {
                    Console.WriteLine(_shipments[i]);
                }
            }

        }
    }
}
