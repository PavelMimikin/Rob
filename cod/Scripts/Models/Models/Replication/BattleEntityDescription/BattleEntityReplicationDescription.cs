using System.Runtime.CompilerServices;
using Framework.Replication.EnumItem;

namespace Models.Replication.BattleEntityDescription
{
	public class BattleEntityReplicationDescription : EnumItem
	{
		[CompilerGenerated]
		private readonly int _003CMaxCount_003Ek__BackingField;

		public int MaxCount
		{
			[CompilerGenerated]
			get
			{
				return _003CMaxCount_003Ek__BackingField;
			}
		}

		public BattleEntityReplicationDescription(string id, int index, int maxCount)
			: base(null, 0)
		{
		}
	}
}
