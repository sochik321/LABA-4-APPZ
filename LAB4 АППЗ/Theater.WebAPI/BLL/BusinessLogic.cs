using Theater.DAL;

namespace Theater.BLL
{
    public class PlayDTO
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

    public class TicketDTO
    {
        public int Id { get; set; }
        public string PlayTitle { get; set; } = string.Empty;
        public decimal PricePaid { get; set; }
    }

    public interface ITheaterService
    {
        void AddPlay(PlayDTO dto);
        IEnumerable<PlayDTO> GetAllPlays();
        TicketDTO BuyTicket(int playId);
        void ReturnTicket(int ticketId);
        IEnumerable<TicketDTO> GetActiveTickets();
    }

    public class TheaterService : ITheaterService
    {
        private readonly IUnitOfWork _uow;

        public TheaterService(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public void AddPlay(PlayDTO d)
        {
            _uow.Plays.Add(new PlayEntity
            {
                Title = d.Title,
                Author = d.Author,
                Genre = d.Genre,
                Date = d.Date,
                TotalSeats = d.TotalSeats,
                AvailableSeats = d.TotalSeats,
                BasePrice = d.BasePrice
            });

            _uow.SaveChanges();
        }

        public IEnumerable<PlayDTO> GetAllPlays()
        {
            return _uow.Plays.GetAll().Select(p => new PlayDTO
            {
                Id = p.Id,
                Title = p.Title,
                Author = p.Author,
                Genre = p.Genre,
                Date = p.Date,
                TotalSeats = p.TotalSeats,
                AvailableSeats = p.AvailableSeats,
                BasePrice = p.BasePrice
            });
        }

        public TicketDTO BuyTicket(int playId)
        {
            var play = _uow.Plays.GetById(playId)
                ?? throw new Exception("Виставу не знайдено!");

            if (play.AvailableSeats <= 0)
                throw new Exception("Немає вільних місць!");

            if (play.Date < DateTime.Now)
                throw new Exception("Вистава вже пройшла!");

            play.AvailableSeats--;

            var ticket = new TicketEntity
            {
                PlayId = play.Id,
                PurchaseDate = DateTime.Now,
                PricePaid = play.BasePrice,
                IsReturned = false
            };

            _uow.Tickets.Add(ticket);
            _uow.Plays.Update(play);
            _uow.SaveChanges();

            return new TicketDTO
            {
                Id = ticket.Id,
                PlayTitle = play.Title,
                PricePaid = ticket.PricePaid
            };
        }

        public void ReturnTicket(int ticketId)
        {
            var ticket = _uow.Tickets.GetById(ticketId)
                ?? throw new Exception("Квиток не знайдено!");

            if (ticket.IsReturned)
                throw new Exception("Квиток уже повернуто!");

            var play = _uow.Plays.GetById(ticket.PlayId)
                ?? throw new Exception("Виставу не знайдено!");

            if ((play.Date - DateTime.Now).TotalDays < 2)
                throw new Exception("Повернення неможливе! До вистави менше 2 днів.");

            ticket.IsReturned = true;
            ticket.PricePaid *= 0.8m;

            play.AvailableSeats++;

            _uow.Tickets.Update(ticket);
            _uow.Plays.Update(play);

            _uow.SaveChanges();
        }

        public IEnumerable<TicketDTO> GetActiveTickets()
        {
            var titles = _uow.Plays.GetAll()
                .ToDictionary(p => p.Id, p => p.Title);

            return _uow.Tickets
                .Find(t => !t.IsReturned)
                .Select(t => new TicketDTO
                {
                    Id = t.Id,
                    PlayTitle = titles.GetValueOrDefault(t.PlayId, "Невідомо"),
                    PricePaid = t.PricePaid
                });
        }
    }
}