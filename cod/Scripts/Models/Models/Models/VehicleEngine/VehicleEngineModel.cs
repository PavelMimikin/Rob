using Framework.Replication.Data.Primitive;
using Models.Models.VehicleEngineSettings;

namespace Models.Models.VehicleEngine
{
	public class VehicleEngineModel
	{
		private readonly IPrimitiveData<bool> _engineActive;

		private readonly IPrimitiveData<long> _engineStateChangeOverTs;

		private readonly VehicleEngineSettingsModel _settings;

		public bool IsActive
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public long StateChangeOverTs
		{
			get
			{
				return 0L;
			}
			set
			{
			}
		}

		public VehicleEngineModel(IPrimitiveData<bool> engineActive, IPrimitiveData<long> engineStateChangeOverTs, VehicleEngineSettingsModel settings)
		{
		}

		public bool IsEnoughSpeedForHandlingByData(long now)
		{
			return false;
		}

		public float CalculateNormalizedSpeed(long now, bool isActive, long stateChangeOverTs)
		{
			return 0f;
		}

		public float CalculateNormalizedSpeedByData(long now)
		{
			return 0f;
		}

		public void SwitchState(long now, bool oldIsActive, long oldStateChangeOverTs, out bool newIsActive, out long newStateChangeOverTs)
		{
			newIsActive = default(bool);
			newStateChangeOverTs = default(long);
		}
	}
}
