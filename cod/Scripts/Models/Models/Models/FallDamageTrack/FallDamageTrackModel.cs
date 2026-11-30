using Framework.Replication.Data.Primitive;

namespace Models.Models.FallDamageTrack
{
	public class FallDamageTrackModel
	{
		private readonly IPrimitiveData<bool> _fallDamageTrackActive;

		private readonly IPrimitiveData<float> _fallDamageTrackStartPositionY;

		public bool IsActive
		{
			get
			{
				return false;
			}
		}

		public float StartPositionY
		{
			get
			{
				return 0f;
			}
		}

		public FallDamageTrackModel(IPrimitiveData<bool> fallDamageTrackActive, IPrimitiveData<float> fallDamageTrackStartPositionY)
		{
		}

		public void Start(float positionY)
		{
		}

		public void Stop()
		{
		}
	}
}
