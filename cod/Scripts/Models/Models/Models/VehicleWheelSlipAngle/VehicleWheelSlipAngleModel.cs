using Framework.Replication.Data.Primitive;
using Models.Models.Quantize;

namespace Models.Models.VehicleWheelSlipAngle
{
	public class VehicleWheelSlipAngleModel
	{
		private readonly IPrimitiveData<int> _valueData;

		private readonly IPrimitiveData<bool> _isSignPositiveData;

		private readonly QuantizeModel _quantizeModel;

		public float Value
		{
			get
			{
				return 0f;
			}
		}

		public int Sign
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public VehicleWheelSlipAngleModel(IPrimitiveData<int> valueData, IPrimitiveData<bool> isSignPositiveData)
		{
		}

		public void Set(int quantizedValue)
		{
		}

		public void ConvertToDiscrete(float value, out float discreteValue, out int quantizedValue)
		{
			discreteValue = default(float);
			quantizedValue = default(int);
		}
	}
}
