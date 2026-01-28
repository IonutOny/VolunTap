using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VolunTap.Resources.Core
{
    public static class BlockchainConfig
    {
        // Creeaza un obiect BlockchainService
        //string rpcUrl = "http://127.0.0.1:7545";  // DOAR PENTRU WINDOWS
        public static string rpcUrl = "https://749d-81-196-230-4.ngrok-free.app";  // URL-ul RPC al retelei pentru ANDROID
        public static string contractAddress = "0xEF07643A69331E33792bF828C781C20D4cf72439"; // Adresa contractului
        public static string accountAddress = "0xE59F4D8D9aD0c0f5492287d41d81Bb0A55C3bCfe"; // Adresa contului
    }

}
