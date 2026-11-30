using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Models.Data.Clan;
using Models.Data.Settlement;

namespace Models.Data.RealmInfo.OwnedSettlements
{
	public class OwnedSettlementData : CompositeData
	{
		[CompilerGenerated]
		private readonly NicknameData _003COwnerName_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SettlementNameData _003CSettlementName_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ClanTagData _003CClanTagData_003Ek__BackingField;

		public NicknameData OwnerName
		{
			[CompilerGenerated]
			get
			{
				return _003COwnerName_003Ek__BackingField;
			}
		}

		public SettlementNameData SettlementName
		{
			[CompilerGenerated]
			get
			{
				return _003CSettlementName_003Ek__BackingField;
			}
		}

		public ClanTagData ClanTagData
		{
			[CompilerGenerated]
			get
			{
				return _003CClanTagData_003Ek__BackingField;
			}
		}
	}
}
