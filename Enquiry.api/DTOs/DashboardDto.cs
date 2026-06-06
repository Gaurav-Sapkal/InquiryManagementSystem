namespace Enquiry.api.DTOs
{
    public class DashboardDto
    {
        public int TotalEnquiries { get; set; }

        public int PendingEnquiries { get; set; }

        public int InProgressEnquiries { get; set; }

        public int ResolvedEnquiries { get; set; }

        public int TotalServices { get; set; }

        public int TotalUsers { get; set; }
    }
}
