using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Enquiry.api.Models
{
    public class EnquiryReply
    {
        [Key]
        public int ReplyId { get; set; }

        public int EnquiryId { get; set; }

        [ForeignKey(nameof(EnquiryId))]
        public EnquiryMaster? Enquiry { get; set; }

        public int UserId { get; set; }

        [ForeignKey(nameof(UserId))]
        public User? User { get; set; }

        public string Message { get; set; } = string.Empty;

        public DateTime CreatedDate { get; set; } = DateTime.Now;
    }
}
