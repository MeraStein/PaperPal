using Microsoft.EntityFrameworkCore;
using PaperPal.Shared.Models; 

namespace PaperPal.Data 
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        // טבלה שעמודותיה מסוג אלמנט ומסמן מאיזו מחלקה יורשת בדיוק והאם
        public DbSet<ElementTypeBase> ElementTypes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<ElementTypeBase>()
                .HasDiscriminator<string>("Discriminator")
                .HasValue<ElementTypeBase>("BaseElement")
                .HasValue<TextElementType>("TextElement")  
                .HasValue<FileElementType>("FileElement"); 
        }
    }
}
