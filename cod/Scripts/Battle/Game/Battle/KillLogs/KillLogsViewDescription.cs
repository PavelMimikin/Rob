using Kefir.InspectorAttributes;
using UnityEngine;

namespace Game.Battle.KillLogs
{
	[InfoBox("Настройки киллогов.\nНастройки для оружия и гранат находятся в их собственных WeaponViewDescriptions и GrenadeViewDescriptions.\nНастройки цветов для группы берутся из ColorsPartyViewDescription.", KMessageType.Info, "https://confluence.i.kefir.games/pages/viewpage.action?pageId=156143535")]
	public class KillLogsViewDescription : ScriptableObject
	{
		[field: SerializeField]
		[field: TooltipIcon("Стандартный размер иконки", null)]
		public KillLogIconSize DefaultSize { get; private set; }

		[field: Header("Icons")]
		[field: SerializeField]
		[field: TooltipIcon("Иконка атаки ближнего боя", null)]
		public Sprite MeleeIcon { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Иконка нокаута", null)]
		public Sprite KnockedOutIcon { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Иконка смерти не от игроков", null)]
		public Sprite DeathIcon { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Иконка ареста (когда таймер начался)", null)]
		public Sprite HandcuffIcon { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Иконка ареста (когда таймер закончился)", null)]
		public Sprite ArrestIcon { get; private set; }
	}
}
