namespace Game.Battle.Entities.DeferredOpen
{
	public class DeferredOpenModel
	{
		private DeferredOpenEntity _entityToOpen;

		public bool TryGetContainerToOpen(out DeferredOpenEntity container)
		{
			container = null;
			return false;
		}

		public void Set(DeferredOpenEntity entity)
		{
		}

		public void Clear()
		{
		}
	}
}
