namespace Enquiry.api.DTOs
{
    public class AddReplyDto
    {

        public int EnquiryId { get; set; }

        public string Message { get; set; } = string.Empty;
    }
}
