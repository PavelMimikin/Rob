namespace Models.Models.ShotDebugInfoModel
{
	public interface IShotDebugInfoModel
	{
		bool IsEnabled { get; set; }

		ShotDebugInfo ShotDebugInfo { get; set; }
	}
}
