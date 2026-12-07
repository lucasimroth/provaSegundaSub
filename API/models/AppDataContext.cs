using System.Data.Common;
using System.Net;
using Microsoft.EntityFrameworkCore;

namespace API.models;

public class AppDataContext : DbContext{
    public DbSet<ImcModel> ImcModel{get;set;}

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder){
        optionsBuilder.UseSqlite("Data Source=LucasImroth.db");
    }
}