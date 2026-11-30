namespace ClientCore.Time.TimeUpdater
{
	public interface ITimeUpdater
	{
		void Update(long rawRtt);
	}
}
