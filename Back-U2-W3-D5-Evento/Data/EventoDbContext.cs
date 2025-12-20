using Back_U2_W3_D5_Evento.Model.Entity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Back_U2_W3_D5_Evento.Data
{
    public class EventoDbContext:IdentityDbContext<ApplicationUser,IdentityRole,string>
    {
        public EventoDbContext(DbContextOptions<EventoDbContext> options) : base(options)
        { }
            public DbSet<Artista> Artisti { get; set; }
            public DbSet<Biglietto> Biglietti { get; set; }
            public DbSet<Evento> Eventi { get; set; }
        

    }
}
