namespace library
{
    using System;
    using System.Data.Entity;
    using System.Data.Entity.Infrastructure;

    public partial class Gerasimova_BDlibrariesEntities : DbContext
    {
        private static Gerasimova_BDlibrariesEntities _context;
        public static Gerasimova_BDlibrariesEntities GetContext()
        {
            if (_context == null)
                _context = new Gerasimova_BDlibrariesEntities();
            return _context;
        }

        public Gerasimova_BDlibrariesEntities()
            : base("name=Gerasimova_BDlibrariesEntities")
        {
        }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            // УБРАТЬ эту строку - она конфликтует с Code First подходом
            // throw new UnintentionalCodeFirstException();

            // Конфигурация для составного ключа
            modelBuilder.Entity<BookAuthors>()
                .HasKey(ba => new { ba.book_id, ba.author_id });

            // Связи
            modelBuilder.Entity<BookAuthors>()
                .HasRequired(ba => ba.Literature)
                .WithMany()
                .HasForeignKey(ba => ba.book_id)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<BookAuthors>()
                .HasRequired(ba => ba.Authors)
                .WithMany()
                .HasForeignKey(ba => ba.author_id)
                .WillCascadeOnDelete(false);

            base.OnModelCreating(modelBuilder);
        }

        public DbSet<Authors> Authors { get; set; }
        public DbSet<BookLoans> BookLoans { get; set; }
        public DbSet<Categories> Categories { get; set; }
        public DbSet<Libraries> Libraries { get; set; }
        public DbSet<Literature> Literature { get; set; }
        public DbSet<Publishers> Publishers { get; set; }
        public DbSet<Readers> Readers { get; set; }
        public DbSet<ReadingRooms> ReadingRooms { get; set; }
        public DbSet<BookAuthors> BookAuthors { get; set; }
    }
}