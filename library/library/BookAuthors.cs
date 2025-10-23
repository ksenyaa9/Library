using System.ComponentModel.DataAnnotations;

namespace library
{
    public partial class BookAuthors
    {
        [Key]
        [System.ComponentModel.DataAnnotations.Schema.Column(Order = 1)]
        public int book_id { get; set; }

        [Key]
        [System.ComponentModel.DataAnnotations.Schema.Column(Order = 2)]
        public int author_id { get; set; }

        [System.ComponentModel.DataAnnotations.Schema.ForeignKey("book_id")]
        public virtual Literature Literature { get; set; }

        [System.ComponentModel.DataAnnotations.Schema.ForeignKey("author_id")]
        public virtual Authors Authors { get; set; }
    }
}