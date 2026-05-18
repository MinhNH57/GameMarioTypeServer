using ModularLLaptop.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityGame.Data;
using UnityGame.Model;

namespace UnityGame.Service
{
    public class PlayerService : IPlayerService
    {
        private readonly UnityGameDbContext _context;

        public PlayerService(UnityGameDbContext context)
        {
            _context = context;
        }
        public GamePlayer AddPlayer(GamePlayer gamePlayer)
        {
            var response = new GamePlayer()
            {
                PlayerName = gamePlayer.PlayerName,
                HightScore = 0
            };
            _context.CatalogPlayer.Add(response); 
            _context.SaveChanges(); 
            return response;
        }

        public bool DeletePlayer(Guid id)
        {
            var playerDelete = _context.CatalogPlayer.Where(x => x.Id == id).FirstOrDefault();
            if (playerDelete == null) return false;
            var response = _context.CatalogPlayer.Where(x => x.Id == id).FirstOrDefault();
            if(response != null)
            {
                _context.CatalogPlayer.Remove(playerDelete);
                _context.SaveChanges(); 
                return true;
            }
            else
            {
                return false;
            }
        }

        public List<GamePlayer> GetListPlayer()
        {
            return _context.CatalogPlayer.ToList();
        }

        public GamePlayer GetPlayer(Guid id)
        {
            return _context.CatalogPlayer.FirstOrDefault(x => x.Id == id) ?? new GamePlayer(); 
        }

        public GamePlayer UpdatePlayer(GamePlayer player)
        {
            var playerUpdate = _context.CatalogPlayer.FirstOrDefault(y => y.Id == player.Id);
            if (playerUpdate != null)
            {
                playerUpdate.PlayerName = player.PlayerName;
                playerUpdate.HightScore = player.HightScore;    
                _context.CatalogPlayer.Update(playerUpdate);
                _context.SaveChanges();
            }
            return player;  
        }
    }
}
