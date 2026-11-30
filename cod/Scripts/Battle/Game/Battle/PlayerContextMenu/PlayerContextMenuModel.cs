using Game.Battle.EntityModel.BattleCharacter;
using Game.Shared.Models.Screens;

namespace Game.Battle.PlayerContextMenu
{
	public class PlayerContextMenuModel : ScreenModel
	{
		public BattleCharacterEntityModel Target { get; set; }
	}
}
