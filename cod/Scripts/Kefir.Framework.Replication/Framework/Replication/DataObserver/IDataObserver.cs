namespace Framework.Replication.DataObserver
{
	public interface IDataObserver : IDataObserverNode
	{
		void Activate();

		void Deactivate();
	}
}
