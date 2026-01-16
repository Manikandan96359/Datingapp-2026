using System;
using API.entities;
using Microsoft.EntityFrameworkCore;

namespace API.Data;

public class AppDbContext(DbContextOptions Options) : DbContext(Options)   
{
   public DbSet<AppUser> Users { get; set; }         
}
