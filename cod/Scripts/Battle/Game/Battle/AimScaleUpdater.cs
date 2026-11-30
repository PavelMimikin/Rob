using Core.Updater;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Battle
{
	public class AimScaleUpdater : IUpdater
	{
		private readonly CanvasScaler _viewCanvasNoScale;

		private readonly Canvas _viewUICanvas;

		private int _oldScale;

		public AimScaleUpdater(CanvasScaler viewCanvasNoScale, Canvas viewUICanvas)
		{
		}

		public void Update()
		{
		}
	}
}
