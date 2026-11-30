using Framework.Core.Identified;

namespace Framework.Replication.EnumItem
{
	public interface IEnumItem : IIdentified
	{
		int Index { get; }
	}
}
