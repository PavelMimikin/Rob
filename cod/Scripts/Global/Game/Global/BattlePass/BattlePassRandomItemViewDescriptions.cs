using Core;
using Kefir.InspectorAttributes;
using Models.References.BattlePass;

namespace Game.Global.BattlePass
{
	[InfoBox("Клиентский справочник случайных ячеек бесплатных наград батл пасса: иконки, редкость и название.", KMessageType.Info, null)]
	public class BattlePassRandomItemViewDescriptions : ViewDescriptions<BattlePassRandomItemDescription, BattlePassRandomItemViewDescription>
	{
	}
}
