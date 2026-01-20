using System.Runtime.InteropServices.Marshalling;

using CompanyManagement.Models;

public class Program
{
    static void Main()
    {

        Client user = new Client("Golden Farms", "bigpotato@gmail.com");
        Client user1 = new Client("Nike", "niketech@gmail.com");

        user.GetSummary();
        user1.GetSummary();

    }
}