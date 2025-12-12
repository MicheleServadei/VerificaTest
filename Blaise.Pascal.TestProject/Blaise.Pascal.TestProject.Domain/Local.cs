using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Blaise.Pascal.TestProject.Domain
{
    public class Local
    {
        public string Name { get; set; }
        public Event Event { get; set; }
        public Event[,] Matrix { get; set; }
        public Local(string name, Event[,] matrix)
        {
            Name = name;
            Matrix = matrix;
        }
        public void AddEvent(string name, DateOnly date, Event.TagEnum[] tags, float price )
        {

        }
    }
}
