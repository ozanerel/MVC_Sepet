using System;
using System.Collections.Generic;

namespace MVC_Sepet.Models;

public partial class Movie
{
    public int Id { get; set; }

    public string Title { get; set; } = null!;

    public string Genre { get; set; } = null!;

    public DateTime ReleaseDate { get; set; }
}
