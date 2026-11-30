using Framework.Replication.Data.Primitive;

namespace Models.Models.HelicopterRotationInput
{
	public class HelicopterRotationInputModel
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

		public HelicopterRotationInputModel(IPrimitiveData<int> data)
		{
		}
	}
}
