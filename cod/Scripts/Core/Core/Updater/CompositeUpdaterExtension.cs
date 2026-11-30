using System.Collections.Generic;

namespace Core.Updater
{
	public static class CompositeUpdaterExtension
	{
		public static void Update(this List<IDisposableUpdater> updaters)
		{
		}

		public static void Update(this List<IUpdater> updaters)
		{
		}

		public static void Update(this IDisposableUpdater[] updaters)
		{
		}

		public static void Update(this IUpdater[] updaters)
		{
		}
	}
}
