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

namespace Models.Data;

public class UserCommonPartData : CompositeData
{
	public IPrimitiveData<string> Nickname { get; }

	public IPrimitiveData<bool> IsRegisteringPublicId { get; }

	public IPrimitiveData<bool> IsUnbindingPublicId { get; }

	public IPrimitiveData<long> PublicId { get; }

	public IPrimitiveData<string> NewNickname { get; }

	public IPrimitiveData<long> RenameCooldownEndTs { get; }

	public TimestampData CreationTs { get; }

	public IPrimitiveData<bool> IsJoiningRegion { get; }

	public IPrimitiveData<bool> IsLeavingRegion { get; }

	public IPrimitiveData<RegionClusterDescription> Region { get; }

	public CustomizationData Customization { get; }

	public OwnedCharacterSkinsData OwnedCharacterSkins { get; }

	public PlayerVehiclesData Vehicles { get; }

	public IPrimitiveData<int> CryptoCoins { get; }

	public BattlePassPointsData BattlePassPoints { get; }

	public BattlePassesData BattlePasses { get; }

	public EmotionsData Emotions { get; }

	public WeaponSkinsData WeaponSkins { get; }

	public PrivateChatUsersData ChatUsers { get; }

	public BlacklistData Blacklist { get; }

	public TattoosData Tattoos { get; }

	public IPrimitiveData<int> ImprisonmentYears { get; }

	public IPrimitiveData<int> ClaimedImprisonmentYears { get; }

	public ReferenceMapData<CodexDescription, CodexEntryData> Codex { get; }

	public IPrimitiveData<PrivateChatFilterDescription> PrivateChatFilter { get; }

	public IPrimitiveData<long> BanEndTs { get; }

	public IPrimitiveData<BanReasonDescription> BanReason { get; }

	public IPrimitiveData<long> VipEndTs { get; }

	public IPrimitiveData<int> BeforePrisonRealmId { get; }

	public RealmNameData BeforePrisonRealmName { get; }
}
