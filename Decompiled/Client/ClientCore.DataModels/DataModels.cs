using ClientCore.DataModel;
using ClientCore.Models.BattleEntityDataModels;
using Framework.Core.BinaryStream;
using Framework.Core.Collections;
using Framework.Replication.Data;
using Framework.Replication.Serializer.Binary.Read;
using Framework.Replication.Serializer.Binary.Write;
using Models.Models.BattleData;
using Models.References.Battle;

namespace ClientCore.DataModels;

public class DataModels : IDataModels
{
	private readonly IReadBinarySerializer _fromSerializer;

	private readonly IReadBinarySerializer _updateSerializer;

	private readonly IWriteBinarySerializer _writeSerializer;

	private readonly IPooledBinaryWriteStream _writeStream;

	public IBattleEntityDataModels BattleEntityDataModels { get; }

	public IDataModel WorldDataModel { get; }

	public IDataModel PlayerBattleDataModel { get; }

	public IDataModel PlayerCharacterDataModel { get; }

	public IDataModel PlayerPartyDataModel { get; }

	public ReadOnly.Dictionary<PlayerRoleDescription, IDataModel> RoleDataModels { get; }

	public IDataModel WorldSettingsOverrideDataModel { get; }

	public IDataModel ShooterDataModel { get; }

	public IDataModel SettlementDataModel { get; }

	public IDataModel ClanBattleDataModel { get; }

	public IDataModel ClanBattleTeamPositionsDataModel { get; }

	public DataModels(IBattleData battleData, IData playerBattleData, IData playerCharacterData, IData playerPartyData, IData clanBattleTeamPositionsData)
	{
	}

	private IDataModel BuildDataModel(bool isPredictable, IData data)
	{
		return null;
	}
}
