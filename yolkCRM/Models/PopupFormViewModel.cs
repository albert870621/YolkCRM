namespace yolkCRM.Models
{
    public class PopupFormViewModel
    {
        public string Title { get; set; }
        public List<DynamicFieldViewModel> Fields { get; set; } = new();
    }

}
