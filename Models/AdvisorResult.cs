using System;

namespace Norion.Advisor.Models
{
    public class AdvisorResult
    {
        public int IdAdvisorResult { get; set; } // Auto-incremented field
        public int ProjectID { get; set; }
        public int UserID { get; set; }
        public int CNPJID { get; set; }
        public int ProductID { get; set; }
        public DateTime SearchDate { get; set; }

        // Constructor for easier initialization
        public AdvisorResult(int projectID, int userID, int cnpjID, int productID, DateTime searchDate)
        {
            ProjectID = projectID;
            UserID = userID;
            CNPJID = cnpjID;
            ProductID = productID;
            SearchDate = searchDate;
        }

        // Default constructor
        public AdvisorResult() { }
    }
}
