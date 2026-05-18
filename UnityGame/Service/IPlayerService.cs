using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityGame.Model;

namespace UnityGame.Service
{
    public interface IPlayerService
    {
        public List<GamePlayer> GetListPlayer();
        public GamePlayer GetPlayer(Guid id);
        public GamePlayer AddPlayer(GamePlayer gamePlayer);
        public GamePlayer UpdatePlayer(GamePlayer gamePlayer);
        public bool DeletePlayer(Guid id);
    }
}
