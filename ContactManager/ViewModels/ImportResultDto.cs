namespace ContactManager.ViewModels
{
    public class ImportResultDto
    {
        public int Inserted { get; set; }
        public int Failed { get; set; }
        public List<ImportRowErrorDto> Errors { get; set; } = new();
    }
}
