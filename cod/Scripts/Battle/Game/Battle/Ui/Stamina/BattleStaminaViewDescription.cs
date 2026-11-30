using Kefir.InspectorAttributes;
using UnityEngine;

namespace Game.Battle.Ui.Stamina
{
	public class BattleStaminaViewDescription : ScriptableObject
	{
		[field: SerializeField]
		[field: TooltipIcon("Задержка на скрытие бара при полном его значениее (в мс)", null)]
		public long CooldownToStartHideView { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Скорость скрытия бара", null)]
		public float HideTime { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Скорость появления бара", null)]
		public float ShowTime { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Пороговое значение, ниже которого меняется цвет основного бара", null)]
		public float LowValue { get; set; }
	}
}
