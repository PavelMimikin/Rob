using Framework.Replication.Data.Primitive;

namespace Models.Models.Crouch
{
	public class CrouchModel
	{
		private readonly IPrimitiveData<bool> _isCrouching;

		private readonly IPrimitiveData<long> _transitionEndTs;

		private readonly long _transitionTime;

		public bool IsCrouching
		{
			get
			{
				return false;
			}
		}

		public long TransitionEndTs
		{
			get
			{
				return 0L;
			}
		}

		public bool IsInTransition
		{
			get
			{
				return false;
			}
		}

		public CrouchModel(IPrimitiveData<bool> isCrouching, IPrimitiveData<long> transitionEndTs, long transitionTime)
		{
		}

		public void SetCrouch(long now, bool value)
		{
		}

		public void StopTransition()
		{
		}

		public void ResetOnRespawn()
		{
		}

		public float GetValue(long now)
		{
			return 0f;
		}
	}
}
