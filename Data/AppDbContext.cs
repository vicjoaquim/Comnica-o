using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Assembleias.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Assembleias.Data
{
   public class AppDbContext : IdentityDbContext<ApplicationUser, IdentityRole, string>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {}

        public DbSet<Post> Posts => Set<Post>();
        public DbSet<Announcement> Announcements => Set<Announcement>();
        public DbSet<Mensagem> Mensagens { get; set; }
        public DbSet<Assembleia> Assembleias { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }

    }
}