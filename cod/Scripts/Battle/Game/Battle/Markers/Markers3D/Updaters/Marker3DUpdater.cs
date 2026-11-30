using Core.Updater;

namespace Game.Battle.Markers.Markers3D.Updaters
{
	public abstract class Marker3DUpdater : IUpdater
	{
		public void Update()
		{
		}

		protected abstract void UpdateVisibility(out bool isActuallyVisible);

		protected abstract void UpdateData();
	}
}
