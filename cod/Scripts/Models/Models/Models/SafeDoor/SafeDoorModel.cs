using System.Runtime.CompilerServices;
using Framework.Replication.Data.Primitive;
using Models.Data;
using Models.References;

namespace Models.Models.SafeDoor
{
	public class SafeDoorModel
	{
		private readonly IPrimitiveData<bool> _isUnlocked;

		private readonly IPrimitiveData<long> _unlockEndTs;

		private readonly IPrimitiveData<bool> _isWaitingForTransition;

		[CompilerGenerated]
		private readonly SafeDoorDescription _003CDescription_003Ek__BackingField;

		public SafeDoorDescription Description
		{
			[CompilerGenerated]
			get
			{
				return _003CDescription_003Ek__BackingField;
			}
		}

		public bool ShouldSwitchState { get; set; }

		public bool IsUnlocked
		{
			get
			{
				return false;
			}
		}

		public bool IsUnlockInProcess
		{
			get
			{
				return false;
			}
		}

		public long UnlockEndTs
		{
			get
			{
				return 0L;
			}
		}

		public bool IsWaitingForTransition
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public SafeDoorModel(SafeDoorData data, SafeDoorDescription description)
		{
		}

		public void StartUnlock(long now)
		{
		}

		public void StopUnlock()
		{
		}

		public void FinishUnlock()
		{
		}

		public void Lock()
		{
		}

		public void Reset()
		{
		}
	}
}
