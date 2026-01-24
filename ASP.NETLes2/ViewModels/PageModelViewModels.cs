using ASP.NETLes2.Models;

namespace ASP.NETLes2.ViewModels
{
    public class PageModelViewModel

    {

        public IEnumerable<Person> People { get; set; } = new List<Person>();

        public IEnumerable<CompanyModel> Companies { get; set; } = new List<CompanyModel>();
        
        public IEnumerable<Ticket> Tickets { get; set; } = new List<Ticket>();

        
    }

}

