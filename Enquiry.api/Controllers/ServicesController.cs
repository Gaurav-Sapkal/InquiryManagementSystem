using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Enquiry.api.Models;

namespace Enquiry.api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ServicesController : ControllerBase
    {
        private readonly EnquiryDbContext _context;


        public ServicesController(EnquiryDbContext context)
        {
            _context = context;
        }

        //GET: api/Services
       [HttpGet]
        public async Task<ActionResult<IEnumerable<Service>>> GetServices()
        {
            return await _context.Service.ToListAsync();
        }



        // GET: api/Services/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Service>> GetServices(int id)
        {
            var services = await _context.Service.FindAsync(id);

            if (services == null)
            {
                return NotFound();
            }

            return services;
        }

        // PUT: api/Services/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutServices(int id, Service services)
        {
            if (id != services.ServiceId)
            {
                return BadRequest();
            }

            _context.Entry(services).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ServicesExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // POST: api/Services
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Service>> PostServices(Service services)
        {
            services.CreatedDate = DateTime.Now;

            _context.Service.Add(services);

            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetServices),
                new { id = services.ServiceId },
                services);
        }

        // DELETE: api/Services/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteServices(int id)
        {
            var services = await _context.Service.FindAsync(id);
            if (services == null)
            {
                return NotFound();
            }

            _context.Service.Remove(services);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool ServicesExists(int id)
        {
            return _context.Service.Any(e => e.ServiceId == id);
        }

    
    }
}
