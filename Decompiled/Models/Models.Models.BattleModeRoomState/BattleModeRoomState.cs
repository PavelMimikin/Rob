using Framework.Replication.Data.Primitive;
using Models.References;

namespace Models.Models.BattleModeRoomState;

public class BattleModeRoomState : IBattleModeRoomState
{
	private readonly BattleModeDescription _targetBattleMode;

	private readonly IPrimitiveData<BattleModeDescription> _battleModeData;

	private readonly IPrimitiveData<UserBattleStateDescription> _battleStateData;

	public bool IsActive => false;

	public UserBattleStateDescription State => null;

	public BattleModeRoomState(BattleModeDescription targetBattleMode, IPrimitiveData<BattleModeDescription> battleModeData, IPrimitiveData<UserBattleStateDescription> battleStateData)
	{
	}
}
