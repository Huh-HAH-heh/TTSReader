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
}
