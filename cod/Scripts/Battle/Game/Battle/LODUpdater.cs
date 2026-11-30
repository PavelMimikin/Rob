namespace Game.Battle
{
	public abstract class LODUpdater
	{
		private bool _isStopped;

		public void Update()
		{
		}

		public void Stop()
		{
		}

		protected abstract void InnerUpdate();

		protected abstract void InnerStart();

		protected abstract void InnerStop();
	}
}
