using Core.Updater;
using Game.Global.Ui;
using UnityEngine;

namespace Game.Global.UI.Tooltip
{
	public class SafeZoneMarginModelUpdater : IUpdater
	{
		private readonly TooltipMarginModel _model;

		private readonly RectTransform _safeZone;

		private readonly RectTransform _parent;

		private readonly Vector3[] _fourCornersArray;

		public SafeZoneMarginModelUpdater(TooltipMarginModel model, RectTransform safeZone)
		{
		}

		public void Update()
		{
		}
	}
}
