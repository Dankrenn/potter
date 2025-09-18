using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace potter.Classes
{
    public class Note
    {
        public int Id { get; set; }
        public int ProjectId { get; set; }
        public int? ChapterId { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public DateTime CreatedAt { get; set; }

        // Для отображения в интерфейсе
        public string ChapterTitle { get; set; }

        public override string ToString()
        {
            return $"{Title} {(ChapterId.HasValue ? $"(Глава: {ChapterTitle})" : "")}";
        }
    }
}
