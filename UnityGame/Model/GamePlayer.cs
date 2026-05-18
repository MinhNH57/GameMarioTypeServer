using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UnityGame.Model
{
    public class GamePlayer
    {
        public Guid Id { get; set; }
        public string? PlayerName { get; set; }
        public int HightScore { get; set; }
    }
}
