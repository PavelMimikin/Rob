using Framework.Replication.Data.Primitive;

namespace Models.Models.HelicopterTiltInput
{
	public class HelicopterTiltInputModel
	{
		private readonly IPrimitiveData<int> _tiltAroundX;

		private readonly IPrimitiveData<int> _tiltAroundZ;

		private float _dataToInputModifier;

		private float _inputToDataModifier;

		public float TiltAroundX
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float TiltAroundZ
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public HelicopterTiltInputModel(IPrimitiveData<int> tiltAroundX, IPrimitiveData<int> tiltAroundZ)
		{
		}
	}
}
