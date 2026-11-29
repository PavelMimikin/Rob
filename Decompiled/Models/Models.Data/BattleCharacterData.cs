using Framework.Replication.Data;

namespace Models.Data;

public class BattleCharacterData : CompositeData
{
	public BattleCharacterCommonData CommonData { get; }

	public BattleCharacterPrivateData PrivateData { get; }

	public BattleCharacterPublicData PublicData { get; }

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
