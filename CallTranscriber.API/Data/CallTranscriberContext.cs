using Microsoft.EntityFrameworkCore;
using CallTranscriber.API.Models;

namespace CallTranscriber.API.Data
{
    /// <summary>
    /// Entity Framework DbContext for transcription data
    /// </summary>
    public class CallTranscriberContext : DbContext
    {
        public CallTranscriberContext(DbContextOptions<CallTranscriberContext> options) : base(options) { }

        public DbSet<Call> Calls { get; set; }
        public DbSet<CallTranscription> Transcriptions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Call configuration
            modelBuilder.Entity<Call>()
                .HasKey(c => c.Id);
            
            modelBuilder.Entity<Call>()
                .Property(c => c.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            // Transcription configuration
            modelBuilder.Entity<CallTranscription>()
                .HasKey(t => t.Id);

            modelBuilder.Entity<CallTranscription>()
                .HasOne(t => t.Call)
                .WithMany(c => c.Transcriptions)
                .HasForeignKey(t => t.CallId);

            modelBuilder.Entity<CallTranscription>()
                .Property(t => t.KeyPhrases)
                .HasConversion(
                    v => string.Join(',', v),
                    v => v.Split(',', System.StringSplitOptions.RemoveEmptyEntries).ToList()
                );

            modelBuilder.Entity<CallTranscription>()
                .Property(t => t.ActionItems)
                .HasConversion(
                    v => string.Join(',', v),
                    v => v.Split(',', System.StringSplitOptions.RemoveEmptyEntries).ToList()
                );
        }
    }
}
