using System.Runtime.CompilerServices;
using Game.Battle.Inputs;
using Game.Shared.Models.Screens;
using Models.References.ClanBattle;

namespace Game.Battle.ClanBattle.ClanProtectingInfo
{
	public class ClanProtectingInfoDialogModel : ScreenModel
	{
		[CompilerGenerated]
		private readonly InputModel _003CScheduleTooltipInputModel_003Ek__BackingField;

		public LocationClanBattleConquestObjectDescription ConquestObject { get; private set; }

		public InputModel ScheduleTooltipInputModel
		{
			[CompilerGenerated]
			get
			{
				return _003CScheduleTooltipInputModel_003Ek__BackingField;
			}
		}

		public bool IsButtonLoading { get; set; }

		public long Timer { get; set; }

		public bool IsBetsPhaseActive { get; set; }

		public bool AvailableByClan { get; set; }

		public bool AvailableByRank { get; set; }

		public bool AvailableByMoney { get; set; }

		public int CurrentClanCoins { get; set; }

		public int ClanBattleBetMinAmount
		{
			get
			{
				return 0;
			}
		}

		public bool AlreadyPlacedBet { get; set; }

		public bool ExpiringResource { get; set; }

		public bool AlreadyOwned { get; set; }

		public void Open(LocationClanBattleConquestObjectDescription conquestObject)
		{
		}
	}
}
