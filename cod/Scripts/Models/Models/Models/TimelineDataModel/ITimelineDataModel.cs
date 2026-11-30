namespace Models.Models.TimelineDataModel
{
	public interface ITimelineDataModel<out T> where T : struct
	{
		T Build();
	}
}
