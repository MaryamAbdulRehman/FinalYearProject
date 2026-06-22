	namespace FYPProject.Models
	{
	public class CreatePresentationViewModel_Duplicate
	{
		public string Title { get; set; } = string.Empty;
		public string Topic { get; set; } = string.Empty;
		public int SlideCount { get; set; }
		public string? Template { get; set; }
		public bool GenerateImages { get; set; }
		public bool GenerateVideo { get; set; }
	}
}