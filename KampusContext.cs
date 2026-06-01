using Microsoft.EntityFrameworkCore;
using BedirhanSivri_Sinav.Models; // Burası da doğru olmalı

namespace BedirhanSivri_Sinav { // Burası da senin proje adın olmalı
    public class KampusContext : DbContext {
        public KampusContext(DbContextOptions<KampusContext> options) : base(options) { }
        public DbSet<Etkinlik> Etkinlikler { get; set; }
    }
}