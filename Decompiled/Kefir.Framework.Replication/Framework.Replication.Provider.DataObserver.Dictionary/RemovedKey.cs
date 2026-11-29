namespace Framework.Replication.Provider.DataObserver.Dictionary;

public readonly struct RemovedKey<T>(T key, int tick) where T : notnull
{
	public readonly T Key = default;

	public readonly int Tick = 0;
}
