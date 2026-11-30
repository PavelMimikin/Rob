namespace Game.Battle.Inputs
{
	public class ShotInputLockModel
	{
		public bool IsShotInputTriggered { get; set; }

		public bool IsLockedBySprint { get; private set; }

		public bool IsLockedByReloading { get; private set; }

		public bool IsLockedByAimTransition { get; private set; }

		public bool IsLockActive
		{
			get
			{
				return false;
			}
		}

		public void SprintLock()
		{
		}

		public void SprintUnlock()
		{
		}

		public void ReloadingLock()
		{
		}

		public void ReloadingUnlock()
		{
		}

		public void AimTransitionLock()
		{
		}

		public void AimTransitionUnlock()
		{
		}
	}
}
