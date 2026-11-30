using Core.Updater;
using Framework.Core.Now;
using Game.Global.Models;
using UnityEngine;

namespace Game.Global.PlotAlarm
{
	public class PlotAlarmViewVisibleUpdater : IUpdater
	{
		private readonly RegionUserModel _regionUserModel;

		private readonly INow _now;

		private readonly GameObject _view;

		private bool _isActive;

		public PlotAlarmViewVisibleUpdater(RegionUserModel regionUserModel, INow now, GameObject view)
		{
		}

		public void Update()
		{
		}

		private bool IsActive()
		{
			return false;
		}
	}
}
