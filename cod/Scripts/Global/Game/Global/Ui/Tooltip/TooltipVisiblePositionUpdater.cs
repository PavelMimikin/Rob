using Core.Pool;
using Core.Updater;
using UnityEngine;

namespace Game.Global.UI.Tooltip
{
	public class TooltipVisiblePositionUpdater : UpdaterPoolItem, IUpdater
	{
		private ItemTooltipView _tooltipView;

		private TooltipModel _tooltipModel;

		private bool _isOpen;

		private Vector2 _oldPosition;

		private Vector2 _oldSize;

		private bool _isDescriptionOpen;

		private bool _isActionOpen;

		public TooltipVisiblePositionUpdater Init(TooltipModel tooltipModel, ItemTooltipView tooltipView)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		private void UpdatePosition()
		{
		}

		void IUpdater.Update()
		{
		}
	}
}
