using Framework.Replication.Data.Primitive;

namespace Models.Models.TakeInHandsIntentionOnEquipDelayEnds
{
	public class TakeInHandsIntentionOnEquipDelayEndsModel
	{
		private readonly IPrimitiveData<bool> _data;

		public bool HasIntention
		{
			get
			{
				return false;
			}
		}

		public TakeInHandsIntentionOnEquipDelayEndsModel(IPrimitiveData<bool> data)
		{
		}

		public void Set()
		{
		}

		public void Unset()
		{
		}
	}
}
