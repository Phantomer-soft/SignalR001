using Microsoft.AspNetCore.SignalR;

namespace SignalR001.Hubs;

public class Hub01 : Hub
{
    public async Task SendMessage(string message)//Istek gelince bu fonksiyon uyansin 
    {
        // gereken islemleri yaptik sayalim 
        
       await Clients.All.SendAsync("ReceiveMessage", message);
       // client de receive message fonksiyonu uyansin  
       // gruptaki tum uyelere gelen mesaji gondereyim 
    }
    
}