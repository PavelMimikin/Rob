using System;

namespace KdTree.Math
{
	[Serializable]
	public class DoubleMath : TypeMath<double>
	{
		public override double MinValue
		{
			get
			{
				return 0.0;
			}
		}

		public override double MaxValue
		{
			get
			{
				return 0.0;
			}
		}

		public override double Zero
		{
			get
			{
				return 0.0;
			}
		}

		public override double NegativeInfinity
		{
			get
			{
				return 0.0;
			}
		}

		public override double PositiveInfinity
		{
			get
			{
				return 0.0;
			}
		}

		public override int Compare(double a, double b)
		{
			return 0;
		}

		public override bool AreEqual(double a, double b)
		{
			return false;
		}

		public override double Add(double a, double b)
		{
			return 0.0;
		}

		public override double Subtract(double a, double b)
		{
			return 0.0;
		}

		public override double Multiply(double a, double b)
		{
			return 0.0;
		}

		public override double DistanceSquaredBetweenPoints(double[] a, double[] b)
		{
			return 0.0;
		}
	}
}
