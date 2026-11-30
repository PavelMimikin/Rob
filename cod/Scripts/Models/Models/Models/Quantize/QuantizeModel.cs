namespace Models.Models.Quantize
{
	public class QuantizeModel
	{
		private readonly float _min;

		private readonly float _quantizeRangeDividedByLength;

		private readonly float _lengthDividedByQuantizeRange;

		public QuantizeModel(float min, float max, int quantizeRange)
		{
		}

		public int Quantize(float value)
		{
			return 0;
		}

		public float Dequantize(int quantizedValue)
		{
			return 0f;
		}
	}
}
