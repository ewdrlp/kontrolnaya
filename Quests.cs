using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace кр1._2
{

    public class Quest
    {
        public string Name { get; set; }
        public string Status { get; set; }
        public int Reward { get; set; }

        public Quest(string name, string status, int reward)
        {
            Name = name;
            Status = status;
            Reward = reward;
        }

        public override string ToString()
        {
            return $"{Name} | {Status} | {Reward}";
        }
    }
}




