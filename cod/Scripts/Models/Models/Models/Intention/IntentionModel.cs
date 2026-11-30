using Framework.Replication.Data.Primitive;

namespace Models.Models.Intention
{
	public class IntentionModel
	{
		private readonly IPrimitiveData<bool> _intention;

		public bool HasIntention
		{
			get
			{
				return false;
			}
		}

		public IntentionModel(IPrimitiveData<bool> intention)
		{
		}

		public void Set()
		{
		}

		public void Clear()
		{
		}
	}
}
