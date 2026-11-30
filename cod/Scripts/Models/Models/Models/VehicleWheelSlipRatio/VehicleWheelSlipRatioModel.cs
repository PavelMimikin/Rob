using Framework.Replication.Data.Primitive;
using Models.Models.CarTireFrictionSettings;
using Models.Models.Quantize;

namespace Models.Models.VehicleWheelSlipRatio
{
	public class VehicleWheelSlipRatioModel
	{
		private readonly IPrimitiveData<int> _valueData;

		private readonly IPrimitiveData<bool> _isSignPositiveData;

		private readonly CarTireFrictionSettingsModel _settings;

		private readonly QuantizeModel _quantizeModel;

		private readonly float _min;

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

		public VehicleWheelSlipRatioModel(IPrimitiveData<int> valueData, IPrimitiveData<bool> isSignPositiveData, CarTireFrictionSettingsModel settings)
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

		private float GetLength()
		{
			return 0f;
		}

		private float Normalize(float value)
		{
			return 0f;
		}

		private float Denormalize(float normalizedValue)
		{
			return 0f;
		}
	}
}
