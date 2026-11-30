using Framework.Replication.Data.Primitive;
using Models.Models.Quantize;

namespace Models.Models.VehicleDirtLevel
{
	public class VehicleDirtLevelModel
	{
		private readonly IPrimitiveData<int> _data;

		private readonly QuantizeModel _quantizeModel;

		private float _value;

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

		public float DequantizedValue
		{
			get
			{
				return 0f;
			}
		}

		public int QuantizedValue
		{
			get
			{
				return 0;
			}
		}

		public VehicleDirtLevelModel(IPrimitiveData<int> data)
		{
		}

		public void InitializeWithQuantizedValue(int value)
		{
		}

		public void Clear()
		{
		}
	}
}
