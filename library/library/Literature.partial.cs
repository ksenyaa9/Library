using System.Collections.Generic;
using System.Linq;

namespace library
{
    public partial class Literature
    {
        // Свойство для отображения авторов в UI
        public string AuthorsDisplay
        {
            get
            {
                if (Authors != null && Authors.Any())
                {
                    var authorNames = Authors.Select(a =>
                        $"{a.last_name} {a.first_name}".Trim());
                    return string.Join(", ", authorNames);
                }
                return "Автор не указан";
            }
        }


    }
}