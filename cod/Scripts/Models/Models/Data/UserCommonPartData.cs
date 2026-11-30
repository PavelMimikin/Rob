using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Framework.Replication.Data.ReferenceMap;
using Models.Data.BattlePass;
using Models.Data.Chat;
using Models.Data.Realm;
using Models.Data.Vehicle;
using Models.Models.SocialModels;
using Models.References;
using Models.References.Ban;

namespace Models.Data
{
	public class UserCommonPartData : CompositeData
	{
		[CompilerGenerated]
		private readonly IPrimitiveData<string> _003CNickname_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CIsRegisteringPublicId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CIsUnbindingPublicId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CPublicId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<string> _003CNewNickname_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CRenameCooldownEndTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TimestampData _003CCreationTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CIsJoiningRegion_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CIsLeavingRegion_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<RegionClusterDescription> _003CRegion_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CustomizationData _003CCustomization_003Ek__BackingField;

		[CompilerGenerated]
		private readonly OwnedCharacterSkinsData _003COwnedCharacterSkins_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PlayerVehiclesData _003CVehicles_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CCryptoCoins_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BattlePassPointsData _003CBattlePassPoints_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BattlePassesData _003CBattlePasses_003Ek__BackingField;

		[CompilerGenerated]
		private readonly EmotionsData _003CEmotions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly WeaponSkinsData _003CWeaponSkins_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PrivateChatUsersData _003CChatUsers_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BlacklistData _003CBlacklist_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TattoosData _003CTattoos_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CImprisonmentYears_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CClaimedImprisonmentYears_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReferenceMapData<CodexDescription, CodexEntryData> _003CCodex_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<PrivateChatFilterDescription> _003CPrivateChatFilter_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CBanEndTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<BanReasonDescription> _003CBanReason_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CVipEndTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CBeforePrisonRealmId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly RealmNameData _003CBeforePrisonRealmName_003Ek__BackingField;

		public IPrimitiveData<string> Nickname
		{
			[CompilerGenerated]
			get
			{
				return _003CNickname_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> IsRegisteringPublicId
		{
			[CompilerGenerated]
			get
			{
				return _003CIsRegisteringPublicId_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> IsUnbindingPublicId
		{
			[CompilerGenerated]
			get
			{
				return _003CIsUnbindingPublicId_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> PublicId
		{
			[CompilerGenerated]
			get
			{
				return _003CPublicId_003Ek__BackingField;
			}
		}

		public IPrimitiveData<string> NewNickname
		{
			[CompilerGenerated]
			get
			{
				return _003CNewNickname_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> RenameCooldownEndTs
		{
			[CompilerGenerated]
			get
			{
				return _003CRenameCooldownEndTs_003Ek__BackingField;
			}
		}

		public TimestampData CreationTs
		{
			[CompilerGenerated]
			get
			{
				return _003CCreationTs_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> IsJoiningRegion
		{
			[CompilerGenerated]
			get
			{
				return _003CIsJoiningRegion_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> IsLeavingRegion
		{
			[CompilerGenerated]
			get
			{
				return _003CIsLeavingRegion_003Ek__BackingField;
			}
		}

		public IPrimitiveData<RegionClusterDescription> Region
		{
			[CompilerGenerated]
			get
			{
				return _003CRegion_003Ek__BackingField;
			}
		}

		public CustomizationData Customization
		{
			[CompilerGenerated]
			get
			{
				return _003CCustomization_003Ek__BackingField;
			}
		}

		public OwnedCharacterSkinsData OwnedCharacterSkins
		{
			[CompilerGenerated]
			get
			{
				return _003COwnedCharacterSkins_003Ek__BackingField;
			}
		}

		public PlayerVehiclesData Vehicles
		{
			[CompilerGenerated]
			get
			{
				return _003CVehicles_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> CryptoCoins
		{
			[CompilerGenerated]
			get
			{
				return _003CCryptoCoins_003Ek__BackingField;
			}
		}

		public BattlePassPointsData BattlePassPoints
		{
			[CompilerGenerated]
			get
			{
				return _003CBattlePassPoints_003Ek__BackingField;
			}
		}

		public BattlePassesData BattlePasses
		{
			[CompilerGenerated]
			get
			{
				return _003CBattlePasses_003Ek__BackingField;
			}
		}

		public EmotionsData Emotions
		{
			[CompilerGenerated]
			get
			{
				return _003CEmotions_003Ek__BackingField;
			}
		}

		public WeaponSkinsData WeaponSkins
		{
			[CompilerGenerated]
			get
			{
				return _003CWeaponSkins_003Ek__BackingField;
			}
		}

		public PrivateChatUsersData ChatUsers
		{
			[CompilerGenerated]
			get
			{
				return _003CChatUsers_003Ek__BackingField;
			}
		}

		public BlacklistData Blacklist
		{
			[CompilerGenerated]
			get
			{
				return _003CBlacklist_003Ek__BackingField;
			}
		}

		public TattoosData Tattoos
		{
			[CompilerGenerated]
			get
			{
				return _003CTattoos_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> ImprisonmentYears
		{
			[CompilerGenerated]
			get
			{
				return _003CImprisonmentYears_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> ClaimedImprisonmentYears
		{
			[CompilerGenerated]
			get
			{
				return _003CClaimedImprisonmentYears_003Ek__BackingField;
			}
		}

		public ReferenceMapData<CodexDescription, CodexEntryData> Codex
		{
			[CompilerGenerated]
			get
			{
				return _003CCodex_003Ek__BackingField;
			}
		}

		public IPrimitiveData<PrivateChatFilterDescription> PrivateChatFilter
		{
			[CompilerGenerated]
			get
			{
				return _003CPrivateChatFilter_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> BanEndTs
		{
			[CompilerGenerated]
			get
			{
				return _003CBanEndTs_003Ek__BackingField;
			}
		}

		public IPrimitiveData<BanReasonDescription> BanReason
		{
			[CompilerGenerated]
			get
			{
				return _003CBanReason_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> VipEndTs
		{
			[CompilerGenerated]
			get
			{
				return _003CVipEndTs_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> BeforePrisonRealmId
		{
			[CompilerGenerated]
			get
			{
				return _003CBeforePrisonRealmId_003Ek__BackingField;
			}
		}

		public RealmNameData BeforePrisonRealmName
		{
			[CompilerGenerated]
			get
			{
				return _003CBeforePrisonRealmName_003Ek__BackingField;
			}
		}
	}
}
