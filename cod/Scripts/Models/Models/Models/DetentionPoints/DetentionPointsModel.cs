using Framework.Replication.Data.Primitive;

namespace Models.Models.DetentionPoints
{
	public class DetentionPointsModel
	{
		private readonly IPrimitiveData<int> _amount;

		private readonly IPrimitiveData<long> _detentionPointDecreaseTs;

		public int Amount
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public long DetentionPointDecreaseTs
		{
			get
			{
				return 0L;
			}
			set
			{
			}
		}

		public long LastKnockdownPointsTs { get; set; }

		public DetentionPointsModel(IPrimitiveData<int> amount, IPrimitiveData<long> detentionPointDecreaseTs)
		{
		}
	}
}
