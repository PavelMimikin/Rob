using Framework.Replication.Data.Primitive;
using Models.References;

namespace Models.Models.ProlongedInteraction
{
	public class ProlongedInteractionModel
	{
		private readonly IPrimitiveData<int> _entityId;

		private readonly IPrimitiveData<long> _endTs;

		private readonly IPrimitiveData<MutuallyExclusiveProcessesDescription> _mutuallyExclusiveProcess;

		public MutuallyExclusiveProcessesDescription Process
		{
			get
			{
				return null;
			}
		}

		public int EntityId
		{
			get
			{
				return 0;
			}
		}

		public long EndTs
		{
			get
			{
				return 0L;
			}
		}

		public bool IsInAnyProcess
		{
			get
			{
				return false;
			}
		}

		public ProlongedInteractionModel(IPrimitiveData<int> entityId, IPrimitiveData<long> endTs, IPrimitiveData<MutuallyExclusiveProcessesDescription> mutuallyExclusiveProcess)
		{
		}

		public bool IsInProcess(MutuallyExclusiveProcessesDescription process)
		{
			return false;
		}

		public void Start(int entityId, long endTs, MutuallyExclusiveProcessesDescription process)
		{
		}

		public void Stop()
		{
		}

		private void Set(int entityId, long endTs, MutuallyExclusiveProcessesDescription description)
		{
		}
	}
}
