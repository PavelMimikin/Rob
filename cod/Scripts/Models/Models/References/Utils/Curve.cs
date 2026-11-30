using System.Collections.Generic;
using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References.Utils
{
	[BinarySerializable]
	public class Curve
	{
		[CompilerGenerated]
		private readonly IReadOnlyList<float> _003CPoints_003Ek__BackingField;

		public IReadOnlyList<float> Points
		{
			[CompilerGenerated]
			get
			{
				return _003CPoints_003Ek__BackingField;
			}
		}

		public Curve(IReadOnlyList<float> points)
		{
		}

		public float CalculateY(float x)
		{
			return 0f;
		}

		private void AssertCalculateYInput(float x)
		{
		}
	}
}
