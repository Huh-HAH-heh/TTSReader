using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookReader.Models
{
   public class BookDocument
    {
      
        public List<Chapter> Chapters { get; set; } = [];
    }
    public class Chapter
    {
        public string Title { get; set; } = string.Empty;
        public List<Paragraph> Paragraphs { get; set; } = [];
    }

    public class Paragraph
    { 
        public ParagraphType Type { get; set; } 
        public List<Sentence> Sentences { get; set; } = [];
     
    }
   public class Sentence
    {
        public string Text { get; set; } = string.Empty;
    }
    public enum ParagraphType
    {
        Paragraph,      // <p>
        Subtitle,       // <subtitle>
        TextAuthor,     // <text-author>
        Epigraph,       // <epigraph>
        Cite,           // <cite>
        Poem,           // <poem>
        Stanza          // <stanza>
    }
    public class ReaderBlock
    {
        public int Index { get; init; }

        public int ChapterIndex { get; init; }

        public string ChapterTitle { get; init; } = "";

        public string Text { get; init; } = "";

        public bool IsCurrent { get; set; }
    }
    public class ChapterInfo
    {
        public int Index { get; init; }

        public string Title { get; init; } = "";

        // Индекс первого абзаца этой главы
        public int FirstBlockIndex { get; init; }
    }
}
