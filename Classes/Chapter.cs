using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace potter
{
    public class Chapter
    {
        public int Id { get; set; }
        public int ProjectId { get; set; }
        public int? ParentId { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public int OrderNum { get; set; }
        public int WordCount { get; set; }
        public bool IsScene { get; set; }
    }

}
