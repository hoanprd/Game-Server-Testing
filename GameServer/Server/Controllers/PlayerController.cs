using Microsoft.AspNetCore.Mvc;
using SharedLibrary;

namespace Server.Controllers;

[ApiController]
[Route("[Controller]")]
public class PlayerController : ControllerBase
{
    [HttpGet]
    public Player Get()
    {
        var player = new Player();

        return player;
    }

    [HttpPost]
    public Player Post(Player player)
    {
        Console.WriteLine("Alo");
        return player;
    }
}

