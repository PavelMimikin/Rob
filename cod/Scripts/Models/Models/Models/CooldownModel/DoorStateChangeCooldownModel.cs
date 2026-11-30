using Framework.Replication.Data.Primitive;
using Models.Models.DescriptionModel;
using Models.References.Door;

namespace Models.Models.CooldownModel
{
	public class DoorStateChangeCooldownModel
	{
		private readonly IPrimitiveData<long> _cooldownStartTs;

		private readonly DescriptionModel<LocationDoorBaseDescription> _description;

		public long StartTs
		{
			get
			{
				return 0L;
			}
		}

		public long OverTs
		{
			get
			{
				return 0L;
			}
		}

		private long CooldownDuration
		{
			get
			{
				return 0L;
			}
		}

		public DoorStateChangeCooldownModel(IPrimitiveData<long> cooldownStartTs, DescriptionModel<LocationDoorBaseDescription> description)
		{
		}

		public long GetElapsedTime(long now)
		{
			return 0L;
		}

		public long GetLeftTime(long now)
		{
			return 0L;
		}

		public bool InProcess(long now)
		{
			return false;
		}

		public void Set(long now)
		{
		}

		public void Clear()
		{
		}
	}
}
