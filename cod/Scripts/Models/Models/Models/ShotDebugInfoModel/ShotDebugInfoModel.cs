namespace Models.Models.ShotDebugInfoModel
{
	public class ShotDebugInfoModel : IShotDebugInfoModel
	{
		public bool IsEnabled { get; set; }

		public ShotDebugInfo ShotDebugInfo { get; set; }
	}
}
