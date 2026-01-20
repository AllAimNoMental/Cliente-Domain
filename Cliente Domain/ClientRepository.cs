using System;
using System.Collections.Generic;
using System.Text;
using CompanyManagement.Models;

namespace CompanyManagemenT.Services
{
    class Repository()
    {

        public Dictionary<Guid, Client> StoredClients;

    public  void AddClient(Client client )
        {
            StoredClients[client.ID] = client;
                 
        }

    }





}
