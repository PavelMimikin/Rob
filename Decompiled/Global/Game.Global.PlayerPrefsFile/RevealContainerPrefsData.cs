using Framework.Replication.Data;
using Framework.Replication.Data.Dictionary;
using Framework.Replication.Data.Primitive;

namespace Game.Global.PlayerPrefsFile;

public class RevealContainerPrefsData : CompositeData
{
	public const int PermanentCapacity = 8;

	public const int TemporaryCapacity = 64;

	public static int MaxLenght => 0;

	public IPrimitiveData<long> RevealId { get; }

	public DictionaryData<int, IPrimitiveData<string>> Snapshot { get; }
}
