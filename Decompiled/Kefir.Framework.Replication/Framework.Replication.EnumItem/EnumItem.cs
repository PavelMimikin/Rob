using Framework.Core.Identified;

namespace Framework.Replication.EnumItem;

public abstract class EnumItem : Identified, IEnumItem, IIdentified
{
	public int Index { get; }

	protected EnumItem(string id, int index)
		: base(null)
	{
	}
}
