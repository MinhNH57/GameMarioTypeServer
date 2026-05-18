using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using UnityGame.Model;
using UnityGame.Service;

namespace Modular_Monothic.Controllers
{
    public class PlayerUnityController : Controller
    {
        public IPlayerService _service {  get; set; }    
        public PlayerUnityController(IPlayerService service)
        {
            _service = service; 
        }

        [HttpGet("Unity/Player")]
        public List<GamePlayer> GetAllPlayer()
        {
            return _service.GetListPlayer();
        }

        [HttpPost("Unity/AddPlayer")]
        public IActionResult AddNewPlayer([FromBody] GamePlayer newPlayer)
        {
            var s = _service.AddPlayer(newPlayer);

            if (string.IsNullOrEmpty(s.PlayerName))
            {
                return BadRequest("Không thêm được");
            }

            return Ok(s);
        }

        [HttpPut("Unity/UpdatePlayer")]
        public IActionResult UpdatePlayer( [FromBody] GamePlayer updatePlayer)
        {
            Console.WriteLine($"Id: {updatePlayer.Id}");
            Console.WriteLine($"PlayerName: {updatePlayer.PlayerName}");
            Console.WriteLine($"HightScore: {updatePlayer.HightScore}");
            var s = _service.UpdatePlayer(updatePlayer);
            return Ok(s);   
        }

        [HttpDelete("Unity/DeletePlayer")]
        public IActionResult DeletePlayer(Guid Id)
        {
            var s = _service.DeletePlayer(Id);
            if(s)
            {
                return Ok();
            }
            else
            {
                return BadRequest();
            }
        }

        [HttpGet("Unity/GetPlayerId/{id}")]
        public IActionResult GetPlayer(Guid id)
        {
            var s = _service.GetPlayer(id);
            return Ok(s);
        }
    }
}
