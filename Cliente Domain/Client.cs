using System;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;
using System.Text;

namespace CompanyManagement.Models
{
    public class Client
    {

        public string Name;
        public string Email;
        public Guid ID;
        DateTime CreateOn;
        public bool IsActive { get; private set; }

    
        public Client(string name, string email)

        {
            IsActive = true;
            Name = name;
            Email = email;
            ID = Guid.NewGuid();
            CreateOn = DateTime.Now;

        }

        public Client(string name, string email, Guid iD, DateTime createOn, bool isActive)
        {
            ID = iD;
            CreateOn = createOn;
            IsActive = isActive;
            Name = name;
            Email = email;
        }
        public void GetSummary()
        {
            Console.WriteLine("Client: " + Name);
            Console.WriteLine("Email:" + Email);
            Console.WriteLine("Status:" + IsActive);
            Console.WriteLine("Created:" + CreateOn);

        }
        public void Desactivate()
        {
            IsActive = false;   
        }
    }
}
