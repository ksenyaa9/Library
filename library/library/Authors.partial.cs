using System.Collections.Generic;
using System.Linq;

namespace library
{
    public partial class Authors
    {
        public string FullName
        {
            get
            {
                var names = new[] { last_name, first_name, patronymic }
                    .Where(name => !string.IsNullOrWhiteSpace(name));
                return string.Join(" ", names);
            }
        }

        // Навигационное свойство для связи с книгами через BookAuthors
        public virtual ICollection<BookAuthors> BookAuthors { get; set; }
    }
}