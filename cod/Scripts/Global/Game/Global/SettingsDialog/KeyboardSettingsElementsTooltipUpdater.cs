using Core.Pool;
using Core.Updater;
using Game.Global.SettingsDialog.Views;
using UnityEngine;

namespace Game.Global.SettingsDialog
{
	public class KeyboardSettingsElementsTooltipUpdater : UpdaterPoolItem, IUpdater
	{
		private SettingsDescriptionTooltipView _view;

		private RectTransform _scrollView;

		private InputActions _inputActions;

		private SettingsElementView[] _elementsView;

		private SettingsElementView _hoverElement;

		public KeyboardSettingsElementsTooltipUpdater Init(SettingsDescriptionTooltipView view, RectTransform scrollView, InputActions inputActions)
		{
			return null;
		}

		public void SetElements(SettingsElementView[] elementsView)
		{
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		void IUpdater.Update()
		{
		}
	}
}
