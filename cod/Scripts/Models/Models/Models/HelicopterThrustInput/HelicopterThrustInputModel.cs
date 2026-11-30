using Framework.Replication.Data.Primitive;

namespace Models.Models.HelicopterThrustInput
{
	public class HelicopterThrustInputModel
	{
		private readonly IPrimitiveData<int> _data;

		private float _dataToInputModifier;

		private float _inputToDataModifier;

		public float Value
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public HelicopterThrustInputModel(IPrimitiveData<int> data)
		{
		}
	}
}
