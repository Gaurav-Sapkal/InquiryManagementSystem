using Enquiry.api.DTOs;
using Enquiry.api.Models;
using Enquiry.api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Enquiry.api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EnquiryRepliesController : ControllerBase
    {
        private readonly EnquiryDbContext _context;
        private readonly IEmailService _emailService;

        EnquiryRepliesController(EnquiryDbContext context, IEmailService emailService)
        {
            _context = context;
            _emailService = emailService;
        }

        [HttpPost]
        public async Task<IActionResult> AddReply(AddReplyDto dto)
        {
            var reply = new EnquiryReply
            {
                EnquiryId = dto.EnquiryId,
                UserId = 1, // later get from JWT
                Message = dto.Message
            };

            _context.EnquiryReplies.Add(reply);

            await _context.SaveChangesAsync();

            return Ok(reply);
        }

        [HttpGet("{enquiryId}")]
        public async Task<IActionResult> GetReplies(int enquiryId)
        {
            var replies =
                await _context.EnquiryReplies
                .Where(x => x.EnquiryId == enquiryId)
                .OrderBy(x => x.CreatedDate)
                .ToListAsync();

            return Ok(replies);
        }

    }
}
