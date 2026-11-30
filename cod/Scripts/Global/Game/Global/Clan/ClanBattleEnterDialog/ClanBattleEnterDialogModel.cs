using Game.Global.Clan.Model;
using Game.Shared.Models.Screens;

namespace Game.Global.Clan.ClanBattleEnterDialog
{
	public class ClanBattleEnterDialogModel : ScreenModel
	{
		public ProtectionContext ProtectionContext { get; private set; }

		public bool HasActiveVehicle { get; private set; }

		public void Open(ProtectionContext protectionContext, bool hasActiveVehicle)
		{
		}
	}
}
