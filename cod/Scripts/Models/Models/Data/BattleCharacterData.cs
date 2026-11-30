using System.Runtime.CompilerServices;
using Framework.Replication.Data;

namespace Models.Data
{
	public class BattleCharacterData : CompositeData
	{
		[CompilerGenerated]
		private readonly BattleCharacterCommonData _003CCommonData_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BattleCharacterPrivateData _003CPrivateData_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BattleCharacterPublicData _003CPublicData_003Ek__BackingField;

		public BattleCharacterCommonData CommonData
		{
			[CompilerGenerated]
			get
			{
				return _003CCommonData_003Ek__BackingField;
			}
		}

		public BattleCharacterPrivateData PrivateData
		{
			[CompilerGenerated]
			get
			{
				return _003CPrivateData_003Ek__BackingField;
			}
		}

		public BattleCharacterPublicData PublicData
		{
			[CompilerGenerated]
			get
			{
				return _003CPublicData_003Ek__BackingField;
			}
		}

		public static BattleCharacterData CreateBattleCharacter()
		{
			return null;
		}

		public static BattleCharacterData CreatePrivateBattleCharacter(BattleCharacterCommonData commonData, BattleCharacterPrivateData privateData)
		{
			return null;
		}

		public static BattleCharacterData CreatePublicBattleCharacter(BattleCharacterCommonData commonData, BattleCharacterPublicData publicData)
		{
			return null;
		}

		private BattleCharacterData(BattleCharacterCommonData commonData, BattleCharacterPrivateData privateData, BattleCharacterPublicData publicData)
		{
		}
	}
}
