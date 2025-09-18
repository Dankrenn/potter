using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace potter
{
    public class Character
    {
        public int Id { get; set; }
        public int ProjectId { get; set; }
        public string Name { get; set; }
        public string Role { get; set; }
        public int? Age { get; set; }
        public string Gender { get; set; }
        public string Appearance { get; set; }
        public string Personality { get; set; }
        public string Background { get; set; }
        public string Motivation { get; set; }
        public string Goals { get; set; }
        public string Notes { get; set; }
    }
}
