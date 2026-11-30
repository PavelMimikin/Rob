using System.Collections.Generic;
using Content.ContentWrappers;

namespace Game.Global
{
	public class ScopesLoadingModel
	{
		public bool IsLoading;

		public readonly HashSet<ILoadedContentScope> LoadedScopes;

		public readonly List<ILoadedContentScope> ScopesToLoad;

		public readonly List<ILoadedContentScope> ScopesToUnload;

		public void Load(ILoadedContentScope scope)
		{
		}

		public void UnLoad(ILoadedContentScope scope)
		{
		}
	}
}
