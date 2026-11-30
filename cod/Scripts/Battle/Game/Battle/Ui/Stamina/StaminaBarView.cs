using ColorTheme;
using Kefir.InspectorAttributes;
using UI;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Battle.Ui.Stamina
{
	public class StaminaBarView : BaseHealthBarView
	{
		private float _lowValue;

		[field: SerializeField]
		[field: TooltipIcon("Цвет основного бара при значении ниже порогового", null)]
		private PaletteColor LowValuePaletteColor { get; set; }

		[field: SerializeField]
		[field: TooltipIcon("Цвет основного бара при значении выше порогового", null)]
		private PaletteColor NormalValuePaletteColor { get; set; }

		[field: SerializeField]
		[field: TooltipIcon("Цвет дополнительного бара при значении ниже порогового", null)]
		public PaletteColor LowValueBackPaletteColor { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Цвет дополнительного бара при значении выше порогового", null)]
		public PaletteColor NormalValueBackPaletteColor { get; private set; }

		[field: SerializeField]
		public CanvasGroup CanvasGroup { get; private set; }

		[field: SerializeField]
		public GameObject Container { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Основной прогресс-бар", null)]
		private Image ProgressBase { get; set; }

		[field: SerializeField]
		[field: TooltipIcon("Дополнительный прогресс-бар", null)]
		private Image ProgressBack { get; set; }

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
