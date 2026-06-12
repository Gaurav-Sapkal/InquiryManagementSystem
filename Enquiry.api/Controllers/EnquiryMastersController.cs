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
    public class EnquiryMastersController : ControllerBase
    {
        private readonly EnquiryDbContext _context;

        public EnquiryMastersController(EnquiryDbContext context)
        {
            _context = context;
        }

        // GET: api/EnquiryMasters
        [HttpGet]
        public async Task<ActionResult<IEnumerable<EnquiryMaster>>> GetEnquiryMasters()
        {
            return await _context.EnquiryMasters.ToListAsync();
        }

        // GET: api/EnquiryMasters/5
        [HttpGet("{id}")]
        public async Task<ActionResult<EnquiryMaster>> GetEnquiryMaster(int id)
        {
            var enquiryMaster = await _context.EnquiryMasters.FindAsync(id);

            if (enquiryMaster == null)
            {
                return NotFound();
            }

            return enquiryMaster;
        }

        // PUT: api/EnquiryMasters/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutEnquiryMaster(int id, EnquiryMaster enquiryMaster)
        {
            if (id != enquiryMaster.EnquiryId)
            {
                return BadRequest();
            }

            _context.Entry(enquiryMaster).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!EnquiryMasterExists(id))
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

        // POST: api/EnquiryMasters
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
  public async Task<ActionResult<EnquiryMaster>>
PostEnquiryMaster(
    EnquiryMaster enquiryMaster)
{
    enquiryMaster.CreatedDate =
        DateTime.Now;

    enquiryMaster.Status =
        "Pending";

    _context.EnquiryMasters
            .Add(enquiryMaster);

    await _context.SaveChangesAsync();

    return Ok(enquiryMaster);
}

        // DELETE: api/EnquiryMasters/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEnquiryMaster(int id)
        {
            var enquiryMaster = await _context.EnquiryMasters.FindAsync(id);
            if (enquiryMaster == null)
            {
                return NotFound();
            }

            _context.EnquiryMasters.Remove(enquiryMaster);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool EnquiryMasterExists(int id)
        {
            return _context.EnquiryMasters.Any(e => e.EnquiryId == id);
        }

        [HttpGet("search")]
        public async Task<IActionResult> GetEnquiries(
string? search)
        {
            var query =
                _context.EnquiryMasters.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(x =>
                    x.Subject.Contains(search) ||
                    x.Description.Contains(search));
            }

            return Ok(await query.ToListAsync());
        }

        [HttpGet("status")]
        public async Task<IActionResult> GetEnquiries(
 string? status,
 string? priority)
        {
            var query =
                _context.EnquiryMasters.AsQueryable();

            if (!string.IsNullOrEmpty(status))
                query =
                    query.Where(x =>
                    x.Status == status);

            if (!string.IsNullOrEmpty(priority))
                query =
                    query.Where(x =>
                    x.Priority == priority);

            return Ok(await query.ToListAsync());
        }

        //pagination
        [HttpGet("paged")]
        public async Task<IActionResult> GetEnquiries(
    int page = 1,
    int pageSize = 10)
        {
            var query =
                _context.EnquiryMasters.AsQueryable();

            var totalCount =
                await query.CountAsync();

            var data =
                await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return Ok(new
            {
                totalCount,
                page,
                pageSize,
                data
            });
        }
    }
}
