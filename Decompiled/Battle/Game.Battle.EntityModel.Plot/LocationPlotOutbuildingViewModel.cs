using System;
using System.Collections.Generic;
using Game.Battle.Entities.Plot.Builder;

namespace Game.Battle.EntityModel.Plot;

public class LocationPlotOutbuildingViewModel
{
	private readonly HashSet<IDisposable> _disposables;

	public PlotOutbuildingView View { get; }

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
