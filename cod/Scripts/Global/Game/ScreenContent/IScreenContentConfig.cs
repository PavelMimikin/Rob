using System;
using System.Collections.Generic;
using Content.ContentWrappers;
using Game.Shared;

namespace Game.ScreenContent
{
	public interface IScreenContentConfig
	{
		IEnumerable<ILoadedContent> Content { get; }

		bool IsContentActual(ILoadScreen screen);

		IDisposable CreateUpdater();
	}
}
