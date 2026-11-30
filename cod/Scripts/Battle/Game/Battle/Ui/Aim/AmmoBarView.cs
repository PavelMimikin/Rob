using ColorTheme;
using Kefir.InspectorAttributes;
using UI;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Battle.Ui.Aim
{
	public class AmmoBarView : BaseHealthBarView
	{
		private float _lowValue;

		[field: SerializeField]
		[field: TooltipIcon("Цвет бара при значении ниже порогового", null)]
		private PaletteColor LowValuePaletteColor { get; set; }

		[field: SerializeField]
		[field: TooltipIcon("Цвет бара при значении выше порогового", null)]
		private PaletteColor NormalValuePaletteColor { get; set; }

		[field: SerializeField]
		[field: TooltipIcon("Прогресс-бар индикации патронов", null)]
		private Image ProgressBar { get; set; }

		[field: SerializeField]
		[field: TooltipIcon("Группа для показа-скрытия бара", null)]
		public CanvasGroup CanvasGroup { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Группа для показа-скрытия бара", null)]
		public GameObject Container { get; private set; }

		public void SetLowValue(float lowValue)
		{
		}

		protected override void ApplyColor(bool isIncrease)
		{
		}

		protected override void SetValue(float current, float target)
		{
		}
	}
}
