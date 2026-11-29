using References.Attributes;

namespace Models.References.Realm;

[BinarySerializable]
public class RealmNamesConfig
{
	public int FirstWordsMaxCount { get; }

	public int SecondWordsMaxCount { get; }

	public RealmNamesConfig(int firstWordsMaxCount, int secondWordsMaxCount)
	{
	}
}
