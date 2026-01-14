namespace MozaicMVC.ViewModels.TeamViewModels
{
    public class TeamUpdateVM
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }

        public IFormFile? ImageUrl { get; set; }

        public int PositionId { get; set; }

        public string PositionName { get; set; }
    }
}
