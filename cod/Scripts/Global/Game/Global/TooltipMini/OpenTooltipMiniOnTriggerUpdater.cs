using Core.Pool;
using Core.Updater;
using Game.Battle.Inputs;
using Game.Global.Ui;
using UnityEngine;

namespace Game.Global.TooltipMini
{
	public class OpenTooltipMiniOnTriggerUpdater : UpdaterPoolItem, IUpdater
	{
		private InputModel _inputModel;

		private TooltipMiniModel _tooltipModel;

		private RectTransform _hoveringTransform;

		private TooltipMiniContext _context;

		private TooltipPositionSettings _tooltipPositionSettings;

		private bool _isOpenedByUs;

		public OpenTooltipMiniOnTriggerUpdater Init(InputModel inputModel, TooltipMiniModel tooltipModel, RectTransform hoveringTransform, TooltipMiniContext context, TooltipPositionSettings tooltipPositionSettings)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		private void CloseOwnTooltip()
		{
		}

		void IUpdater.Update()
		{
		}
	}
}
