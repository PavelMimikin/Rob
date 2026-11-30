using Framework.Replication.Data.Primitive;
using Models.Data;

namespace Models.Models.CopInfo
{
	public class CopInfoModel
	{
		private readonly IPrimitiveData<int> _arrestedBagTrigger;

		private readonly IPrimitiveData<long> _changeRoleCooldownEndTs;

		public int ArrestedBagTrigger
		{
			get
			{
				return 0;
			}
			private set
			{
			}
		}

		public long ChangeRoleCooldownEndTs
		{
			get
			{
				return 0L;
			}
			set
			{
			}
		}

		public CopInfoModel(CopInfoData data)
		{
		}

		public bool HasCooldown(long now)
		{
			return false;
		}

		public void UpdateArrestedBagTrigger()
		{
		}
	}
}
