using Core;
using Kefir.InspectorAttributes;
using Models.References.Character;
using UnityEngine;

namespace Game.Battle
{
	public class DeathReasonViewDescriptions : ViewDescriptions<DeathReasonDescription, DeathReasonViewDescription>
	{
		[field: SerializeField]
		[field: TooltipIcon("Время автоматического возрождения в другой локации при смерти. Меньше, чем значение для сервера, которое задается в BattleWorldConfigs", null)]
		public long DeadCharacterLeaveDelay { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Время автоматического возрождения в другой локации при аресте. Меньше, чем значение для сервера, которое задается в BattleWorldConfigs", null)]
		public long ArrestedCharacterLeaveDelay { get; private set; }
	}
}
