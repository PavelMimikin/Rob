using System.Collections.Generic;

namespace Core.Updater
{
	public class CompositeUpdater : IUpdater
	{
		private readonly List<IUpdater> _updaters;

		public CompositeUpdater(List<IUpdater> updaters)
		{
		}

		public void Update()
		{
		}
	}
}
