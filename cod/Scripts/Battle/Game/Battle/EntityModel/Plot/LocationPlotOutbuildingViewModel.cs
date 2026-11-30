using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Game.Battle.Entities.Plot.Builder;

namespace Game.Battle.EntityModel.Plot
{
	public class LocationPlotOutbuildingViewModel
	{
		private readonly HashSet<IDisposable> _disposables;

		[CompilerGenerated]
		private readonly PlotOutbuildingView _003CView_003Ek__BackingField;

		public PlotOutbuildingView View
		{
			[CompilerGenerated]
			get
			{
				return _003CView_003Ek__BackingField;
			}
		}

		public LocationPlotOutbuildingViewModel(PlotOutbuildingView view)
		{
		}

		public void AddDisposable(IDisposable disposable)
		{
		}

		public void RemoveDisposable(IDisposable disposable)
		{
		}

		public void Dispose()
		{
		}
	}
}
