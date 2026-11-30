using System.Runtime.CompilerServices;
using Framework.Replication.Data.Primitive;
using Models.References;

namespace Models.Models.ExpiringResource
{
	public class ExpiringResourceModel
	{
		private readonly IPrimitiveData<long> _ts;

		private readonly IPrimitiveData<int> _amount;

		[CompilerGenerated]
		private readonly ExpiringResourceDescription _003CDescription_003Ek__BackingField;

		public ExpiringResourceDescription Description
		{
			[CompilerGenerated]
			get
			{
				return _003CDescription_003Ek__BackingField;
			}
		}

		public long Ts
		{
			get
			{
				return 0L;
			}
		}

		public ExpiringResourceModel(IPrimitiveData<long> ts, IPrimitiveData<int> amount, ExpiringResourceDescription description)
		{
		}

		public int GetAmount(long now)
		{
			return 0;
		}

		public bool Check(long now, int amount = 1)
		{
			return false;
		}

		public void IncAmount(long now, int amount = 1)
		{
		}

		public long GetNextAvailableTs(long now)
		{
			return 0L;
		}

		public void Reset(long now)
		{
		}
	}
}
