namespace CTW_PMS_FE.Models.FormTemplate
{
    public class FormTemplateListItem
    {
        public int Id { get; set; }
        public int PlantId { get; set; }
        public string PlantName { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public int InShiftCount { get; set; }
        public int EndShiftCount { get; set; }
        public int DisplayOrder { get; set; }
        public bool IsActive { get; set; }
    }
}
