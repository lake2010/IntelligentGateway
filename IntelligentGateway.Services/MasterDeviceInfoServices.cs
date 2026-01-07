using IntelligentGateway.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;

namespace IntelligentGateway.Services
{
    public class MasterDeviceInfoServices
    {
        public string GenNO()
        {
            NetworkInterface[] nis = NetworkInterface.GetAllNetworkInterfaces();
            foreach (NetworkInterface nic in nis)
            {
                if (nic.NetworkInterfaceType == NetworkInterfaceType.Ethernet)
                {
                    foreach (UnicastIPAddressInformation ip in nic.GetIPProperties().UnicastAddresses)
                    {
                        string IPAddress = ip.Address.ToString();
                        if (!IPAddress.Contains(".")) continue;
                       
                        PhysicalAddress pAddress = nic.GetPhysicalAddress();
                        if (pAddress != null)
                        {
                            return pAddress.ToString();                           
                        }                        
                    }
                }
            }
            return "";
        }
    }
}
