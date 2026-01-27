using System;
using System.Collections.Generic;
using System.Text;
using CompanyManagement.Models;

namespace CompanyManagemenT.Services
{
    class Repository()
    {

        public Dictionary<Guid, Client> StoredClients;
        

        public void AddClient(Client client )
        {
            StoredClients[client.ID] = client;

        }
        public Client? GetClientById(Guid id)
        {
            if (StoredClients.ContainsKey(id))
            {
                return StoredClients[id];

            }
            else
            {
                return null;
            }
        }
        public List<Client> GetAllClients()
        {
            return StoredClients.Values.ToList();
        }
        public List<Client> GetActiveClients()
        {
            List<Client> activeClients = new List<Client>();

            foreach (Client client in StoredClients.Values)
            {
                if (client.IsActive)
                {
                    activeClients.Add(client);
                }
            }
            return activeClients;   

        }
    }

}





}
