using Models.References;

namespace Models.Models.BattleModeRoomState
{
	public interface IBattleModeRoomState
	{
		bool IsActive { get; }

		UserBattleStateDescription State { get; }
	}
}
