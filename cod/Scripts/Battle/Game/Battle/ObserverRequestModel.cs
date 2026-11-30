namespace Game.Battle
{
	public class ObserverRequestModel
	{
		private bool _canOpenObserveDialog;

		public int EntityId { get; private set; }

		public bool HasObserverToOpen
		{
			get
			{
				return false;
			}
		}

		public void ClearObserver()
		{
		}

		public void SetObserver(int entityId)
		{
		}

		public void SetCanOpenObserverDialog(bool value)
		{
		}
	}
}
