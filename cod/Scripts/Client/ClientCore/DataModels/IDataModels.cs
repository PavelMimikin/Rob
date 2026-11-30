using ClientCore.DataModel;
using ClientCore.Models.BattleEntityDataModels;
using Framework.Core.Collections;
using Models.References.Battle;

namespace ClientCore.DataModels
{
	public interface IDataModels
	{
		IBattleEntityDataModels BattleEntityDataModels { get; }

		IDataModel WorldDataModel { get; }

		IDataModel PlayerBattleDataModel { get; }

		IDataModel PlayerCharacterDataModel { get; }

		IDataModel PlayerPartyDataModel { get; }

		ReadOnly.Dictionary<PlayerRoleDescription, IDataModel> RoleDataModels { get; }

		IDataModel WorldSettingsOverrideDataModel { get; }

		IDataModel ShooterDataModel { get; }

		IDataModel SettlementDataModel { get; }

		IDataModel ClanBattleDataModel { get; }

		IDataModel ClanBattleTeamPositionsDataModel { get; }
	}
}
