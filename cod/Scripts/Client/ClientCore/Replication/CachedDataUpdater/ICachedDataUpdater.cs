namespace ClientCore.Replication.CachedDataUpdater
{
	public interface ICachedDataUpdater
	{
		void Update(long now);
	}
}
