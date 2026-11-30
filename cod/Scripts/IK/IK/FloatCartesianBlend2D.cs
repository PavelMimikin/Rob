namespace IK
{
	public class FloatCartesianBlend2D : CartesianBlend2D<float>
	{
		protected override float Multiply(float data, float multiplier)
		{
			return 0f;
		}

		protected override float Sum(float x, float y)
		{
			return 0f;
		}
	}
}
