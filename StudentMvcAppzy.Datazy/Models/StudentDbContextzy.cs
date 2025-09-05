using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace StudentMvcAppzy.Datazy.Models;

public partial class StudentDbContextzy : DbContext
{
    public StudentDbContextzy()
    {
    }

    public StudentDbContextzy(DbContextOptions<StudentDbContextzy> options)
        : base(options)
    {
    }

    public virtual DbSet<Studentzy> Students { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlite("Data Source=..\\studentszy.db");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
