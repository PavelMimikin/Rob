namespace Game.Targets
{
	public class TargetModel
	{
		private int _enableCounter;

		private bool _hasTarget;

		private ITargetProvider _targetProvider;

		private ITargetObject _targetObject;

		public bool MoreThenOneActions { get; private set; }

		public bool IsEnabled
		{
			get
			{
				return false;
			}
		}

		public int CurrentAction { get; private set; }

		public int CurrentActionItem { get; private set; }

		public TargetModel(int enableCounter = 1)
		{
		}

		public int GetGlobalActionIndex()
		{
			return 0;
		}

		public void SetActionByGlobalIndex(int globalIndex)
		{
		}

		public void Disable()
		{
		}

		public void Enable()
		{
		}

		public void NextActionItem()
		{
		}

		public void PrevActionItem()
		{
		}

		public void Clear()
		{
		}

		public void SetTarget(bool hasTarget, ITargetObject targetObject, ITargetProvider targetProvider)
		{
		}

		public bool HasTarget()
		{
			return false;
		}

		public bool TryGetTarget(out ITargetObject targetObject, out ITargetProvider targetProvider)
		{
			targetObject = null;
			targetProvider = null;
			return false;
		}
	}
}
