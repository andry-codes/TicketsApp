using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ReactWithASP.Server.Models.DTOs;
using ReactWithASP.Server.Server.Data;

namespace ReactWithASP.Server.Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TicketsController : ControllerBase
    {
        //private static List<Ticket> tickets = new();

        private readonly AppDbContext _context;
        public TicketsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<TicketResponseDto>>> GetTickets()
        {
            return await _context.Tickets
                .Select(t => new TicketResponseDto
                {
                    Id = t.Id,
                    Title = t.Title,
                    Description = t.Description,
                    Status = t.Status,
                    CreatedDate = t.CreatedDate
                })
                .ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<TicketResponseDto>> GetTicket(int id)
        {
            var ticket = await _context.Tickets.FindAsync(id);
            if (ticket == null) return NotFound();

            return new TicketResponseDto
            {
                Id = ticket.Id,
                Title = ticket.Title,
                Description = ticket.Description,
                Status = ticket.Status,
                CreatedDate = ticket.CreatedDate
            };
        }

        [HttpPost]
        public async Task<ActionResult<TicketResponseDto>> CreateTicket(CreateTicketDto dto)
        {
            var ticket = new Ticket
            {
                Title = dto.Title,
                Description = dto.Description,
                Status = "Open",
                CreatedDate = DateTime.Now
            };

            _context.Tickets.Add(ticket);
            await _context.SaveChangesAsync();

            var response = new TicketResponseDto
            {
                Id = ticket.Id,
                Title = ticket.Title,
                Description = ticket.Description,
                Status = ticket.Status,
                CreatedDate = ticket.CreatedDate
            };
            return CreatedAtAction(nameof(GetTicket), new { id = ticket.Id }, response);

            /*
            ticket.CreatedDate = DateTime.Now;
            ticket.Status = "Open";

            _context.Tickets.Add(ticket);
            await _context.SaveChangesAsync(); ;

            return CreatedAtAction(nameof(GetTicket), new { id = ticket.Id }, ticket);
            */
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTicket(int id, UpdateTicketDto dto)
        {
            var ticket = await _context.Tickets.FindAsync(id);

            if (ticket == null)
                return NotFound();

            ticket.Title = dto.Title;
            ticket.Description = dto.Description;
            ticket.Status = dto.Status;

            await _context.SaveChangesAsync();

            return NoContent();
        


            /*
            var ticket = await _context.Tickets.FindAsync(id);

            if (ticket == null)
                return NotFound();

            ticket.Title = updatedTicket.Title;
            ticket.Description = updatedTicket.Description;
            ticket.Status = updatedTicket.Status;

            await _context.SaveChangesAsync();

            return NoContent();
            */
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTicket(int id)
        {
            var ticket = await _context.Tickets.FindAsync(id);

            if (ticket == null)
                return NotFound();

            _context.Tickets.Remove(ticket);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        /*
        [HttpGet]
        public ActionResult<IEnumerable<Ticket>> GetTickets()
        {
            return Ok(tickets);
        }

        [HttpGet("test")]
        public string Test()
        {
            return "HIT: TicketsController in ASP.NET BACKEND";
        }


        [HttpGet("{id}")]
        public ActionResult<Ticket> GetTicket(int id)
        {
            var ticket = tickets.FirstOrDefault(t => t.Id == id);
            if (ticket == null)
            {
                return NotFound();
            }
            return Ok(tickets);
        }

        [HttpPut("{id}")]
        public IActionResult UpdateTicket(int id, Ticket updatedTicket)
        {
            var ticket = tickets.FirstOrDefault(t=> t.Id == id);
            if (ticket == null)
            {
                return NotFound();
            }
            
            ticket.Title = updatedTicket.Title;
            ticket.Description = updatedTicket.Description;
            ticket.Status = updatedTicket.Status;

            return NoContent();
        }




        [HttpPost]
        public ActionResult<Ticket> CreateTicket(Ticket ticket)
        {
            ticket.Id = tickets.Count + 1;
            ticket.CreatedDate = DateTime.Now;

            tickets.Add(ticket);

            return CreatedAtAction(
                nameof(GetTickets),
                new { id = ticket.Id },
                ticket);
        }
        */
    }
}
