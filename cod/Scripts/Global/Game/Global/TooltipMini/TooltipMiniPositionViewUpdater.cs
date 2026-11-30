using Core;
using Core.Updater;
using UnityEngine;

namespace Game.Global.TooltipMini
{
	public class TooltipMiniPositionViewUpdater : IUpdater
	{
		private readonly SlotTooltipMiniView _tooltipView;

		private readonly TooltipMiniModel _tooltipModel;

		private Vector2 _oldPosition;

		private Vector2 _oldSize;

		private bool _isOpen;

		public TooltipMiniPositionViewUpdater(SlotTooltipMiniView tooltipView, TooltipMiniModel tooltipModel, IRegisterDisposable disposable)
		{
		}

		public void Update()
		{
		}

		private void UpdatePosition()
		{
		}
	}
}
