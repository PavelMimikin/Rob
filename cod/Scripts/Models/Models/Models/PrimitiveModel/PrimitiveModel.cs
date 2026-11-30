using Framework.Replication.Data.Primitive;

namespace Models.Models.PrimitiveModel
{
	public class PrimitiveModel<T> : IPrimitiveModel<T>
	{
		private readonly IPrimitiveData<T> _data;

		public T Value
		{
			get
			{
				return default(T);
			}
			set
			{
			}
		}

		public PrimitiveModel(IPrimitiveData<T> data)
		{
		}
	}
}
