using System;
using System.Collections.Generic;

namespace SP3;

public partial class Author
{
    public int Id { get; set; }

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public virtual ICollection<Book> Books { get; set; } = new List<Book>();
    override public string ToString()
    {
        return $"{Id} {LastName} {FirstName}";
    }
}

