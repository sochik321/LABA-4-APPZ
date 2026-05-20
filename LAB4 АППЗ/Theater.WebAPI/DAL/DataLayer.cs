using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;

namespace Theater.DAL
{
    public class PlayEntity
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public string Genre { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public int TotalSeats { get; set; }
        public int AvailableSeats { get; set; }
        public decimal BasePrice { get; set; }
    }

    public class TicketEntity
    {
        public int Id { get; set; }
        public int PlayId { get; set; }
        public PlayEntity? Play { get; set; }
        public DateTime PurchaseDate { get; set; }
        public decimal PricePaid { get; set; }
        public bool IsReturned { get; set; }
    }

    public class AppDbContext : DbContext
    {
        public DbSet<PlayEntity> Plays { get; set; }
        public DbSet<TicketEntity> Tickets { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source=theater.db");
        }
    }

    public interface IRepository<T> where T : class
    {
        IEnumerable<T> GetAll();
        T? GetById(int id);
        IEnumerable<T> Find(Expression<Func<T, bool>> predicate);
        void Add(T entity);
        void Update(T entity);
    }

    public class GenericRepository<T> : IRepository<T> where T : class
    {
        private readonly DbContext _context;

        public GenericRepository(DbContext context)
        {
            _context = context;
        }

        public IEnumerable<T> GetAll() => _context.Set<T>().ToList();

        public T? GetById(int id) => _context.Set<T>().Find(id);

        public IEnumerable<T> Find(Expression<Func<T, bool>> pred)
            => _context.Set<T>().Where(pred).ToList();

        public void Add(T entity) => _context.Set<T>().Add(entity);

        public void Update(T entity) => _context.Set<T>().Update(entity);
    }

    public interface IUnitOfWork : IDisposable
    {
        IRepository<PlayEntity> Plays { get; }
        IRepository<TicketEntity> Tickets { get; }

        int SaveChanges();
    }

    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context = new();

        public IRepository<PlayEntity> Plays { get; }
        public IRepository<TicketEntity> Tickets { get; }

        public UnitOfWork()
        {
            _context.Database.EnsureCreated();

            Plays = new GenericRepository<PlayEntity>(_context);
            Tickets = new GenericRepository<TicketEntity>(_context);
        }

        public int SaveChanges() => _context.SaveChanges();

        public void Dispose() => _context.Dispose();
    }
}