using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace potter.Classes
{
    public class CharacterRelation
    {
        public int Id { get; set; }
        public int ProjectId { get; set; }
        public int Character1Id { get; set; }
        public int Character2Id { get; set; }
        public string RelationType { get; set; }
        public string Description { get; set; }

        // Для отображения в интерфейсе
        public string Character1Name { get; set; }
        public string Character2Name { get; set; }

        public override string ToString()
        {
            return $"{Character1Name} ↔ {Character2Name}: {RelationType}";
        }
    }
}
