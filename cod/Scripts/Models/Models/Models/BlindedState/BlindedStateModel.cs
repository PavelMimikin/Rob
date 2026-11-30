using Framework.Replication.Data.Primitive;
using Models.Models.PrimitiveModel;
using Models.References.Grenade.BlindedEffect;

namespace Models.Models.BlindedState
{
	public class BlindedStateModel
	{
		private readonly IPrimitiveModel<BlindedEffectDescription> _blindedEffect;

		private readonly IPrimitiveData<long> _lastBlindedStateStartTickIndex;

		public bool IsBlinded
		{
			get
			{
				return false;
			}
		}

		public BlindedEffectDescription BlindedEffect
		{
			get
			{
				return null;
			}
		}

		public long LastBlindedStateStartTickIndex
		{
			get
			{
				return 0L;
			}
		}

		public BlindedStateModel(IPrimitiveModel<BlindedEffectDescription> blindedEffect, IPrimitiveData<long> lastBlindedStateStartTickIndex)
		{
		}

		public void SetBlindedState(long tickIndex, BlindedEffectDescription blindedEffect)
		{
		}

		public void ClearBlindedState()
		{
		}

		public bool TryCalculateElapsedTime(long tickIndex, long tickPeriod, out long elapsedTime)
		{
			elapsedTime = default(long);
			return false;
		}
	}
}
