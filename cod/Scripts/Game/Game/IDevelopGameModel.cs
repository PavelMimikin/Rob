using Framework.Replication.Data;
using Game.Battle;
using Game.Global;
using Game.Global.UserInited;
using Game.Realm;
using Game.Shared;
using GameStates;

namespace Game
{
	public interface IDevelopGameModel
	{
		GlobalModel GlobalModel { get; }

		BattleModel BattleModel { get; }

		RealmModel RealmModel { get; }

		NetworkStatusModel NetworkStatusModel { get; }

		InitedModel RegionUserInitedModel { get; }

		IData RegionUserData { get; }

		ConnectionState ConnectionState { get; }
	}
}
