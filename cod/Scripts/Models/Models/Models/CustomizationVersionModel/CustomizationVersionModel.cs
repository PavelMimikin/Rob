using Framework.Replication.Data.Primitive;

namespace Models.Models.CustomizationVersionModel
{
	public class CustomizationVersionModel : ICustomizationVersionModel
	{
		private readonly IPrimitiveData<int> _data;

		public int Version
		{
			get
			{
				return 0;
			}
		}

		public CustomizationVersionModel(IPrimitiveData<int> data)
		{
		}

		public void Inc()
		{
		}

		public void Clear()
		{
		}
	}
}
