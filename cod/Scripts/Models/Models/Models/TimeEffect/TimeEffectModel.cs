using Framework.Replication.Data.Primitive;
using Models.Data.TimeEffect;
using Models.References.TimeEffect;

namespace Models.Models.TimeEffect
{
	public class TimeEffectModel
	{
		private readonly IPrimitiveData<TimeEffectDescription> _effect;

		private readonly IPrimitiveData<long> _startTs;

		private long _tickEndTs;

		public bool IsActive
		{
			get
			{
				return false;
			}
		}

		public TimeEffectDescription Effect
		{
			get
			{
				return null;
			}
		}

		public long EndTs
		{
			get
			{
				return 0L;
			}
		}

		public long TickEndTs
		{
			get
			{
				return 0L;
			}
		}

		public TimeEffectModel(TimeEffectData data)
		{
		}

		public void Start(TimeEffectDescription effect, long now)
		{
		}

		public void Tick()
		{
		}

		public void Stop()
		{
		}
	}
}
