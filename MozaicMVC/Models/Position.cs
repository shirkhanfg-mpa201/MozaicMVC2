using MozaicMVC.Models.Common;

namespace MozaicMVC.Models
{
    public class Position :BaseEntity
    {
        public string Name { get; set; }
        public ICollection<Team> Teams { get; set; }
    }
}
