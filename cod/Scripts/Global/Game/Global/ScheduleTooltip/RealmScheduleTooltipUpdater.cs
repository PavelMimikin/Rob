using System;
using System.Collections.Generic;
using Content;
using Content.Disposable;
using Core;
using Core.Updater;
using Framework.Core.Now;
using Game.Battle.Inputs;
using Game.Shared.Models;
using Models.Models.UserRegion;

namespace Game.Global.ScheduleTooltip
{
	public class RealmScheduleTooltipUpdater : IUpdater
	{
		private readonly RealmScheduleTooltipView _tooltipView;

		private readonly GlobalUISoundModel _uiSoundModel;

		private readonly IComponentInstantiateContent<RealmScheduleTimeView> _timeTemplate;

		private readonly InputModel _inputModel;

		private readonly INow _now;

		private readonly List<IDisposableContent<RealmScheduleTimeView>> _times;

		private bool _isOpen;

		public RealmScheduleTooltipUpdater(UserRegionModel userRegionModel, RealmScheduleTooltipView tooltipView, GlobalUISoundModel uiSoundModel, IComponentInstantiateContent<RealmScheduleTimeView> timeTemplate, InputModel inputModel, INow now, IRegisterDisposable disposable)
		{
		}

		private void InitDayLabels()
		{
		}

		private static int GetRowIndex(DayOfWeek day)
		{
			return 0;
		}

		public void Update()
		{
		}

		private void PopulateContent(string region)
		{
		}

		private void ClearTimes()
		{
		}
	}
}
