using System;
using System.Collections.Generic;

namespace StudentMvcAppzy.Datazy.Models;

public partial class Studentzy
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public int Age { get; set; }

    public string Course { get; set; } = null!;
}
