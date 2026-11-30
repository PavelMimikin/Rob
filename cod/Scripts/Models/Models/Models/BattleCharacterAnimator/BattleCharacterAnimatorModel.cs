using Framework.Replication.Data.Primitive;
using Models.HitBox.MotionTime;
using Models.Models.Quantize;
using Models.References.Character;

namespace Models.Models.BattleCharacterAnimator
{
	public class BattleCharacterAnimatorModel
	{
		private readonly IPrimitiveData<BattleCharacterAnimatorStateDescription> _state;

		private readonly IPrimitiveData<BlendTreeMotionTime> _lastMotionTime;

		private readonly IPrimitiveData<long> _nativeMotionTimeLastUpdateTs;

		private readonly IPrimitiveData<long> _nativeMotionTimeDuration;

		private readonly IPrimitiveData<int> _nativeMotionTimeValueQuantized;

		private readonly QuantizeModel _nativeMotionTimeValueQuantize;

		public BattleCharacterAnimatorStateDescription State
		{
			get
			{
				return null;
			}
		}

		public BlendTreeMotionTime LastMotionTime
		{
			get
			{
				return null;
			}
		}

		public long NativeMotionTimeLastUpdateTs
		{
			get
			{
				return 0L;
			}
		}

		public long NativeMotionTimeDuration
		{
			get
			{
				return 0L;
			}
		}

		public float NativeMotionTimeValue
		{
			get
			{
				return 0f;
			}
		}

		public BattleCharacterAnimatorModel(IPrimitiveData<BattleCharacterAnimatorStateDescription> state, IPrimitiveData<BlendTreeMotionTime> lastMotionTime, IPrimitiveData<long> nativeMotionTimeLastUpdateTs, IPrimitiveData<long> nativeMotionTimeDuration, IPrimitiveData<int> nativeMotionTimeValueQuantized)
		{
		}

		public void ConvertNativeMotionTimeValueToDiscrete(float value, out float discreteValue, out int quantizedValue)
		{
			discreteValue = default(float);
			quantizedValue = default(int);
		}

		public void Update(BattleCharacterAnimatorStateDescription state, BlendTreeMotionTime lastMotionTime, long nativeMotionTimeLastUpdateTs, long nativeMotionTimeDuration, int nativeMotionTimeValueQuantized)
		{
		}

		public void ResetOnRespawn()
		{
		}
	}
}
