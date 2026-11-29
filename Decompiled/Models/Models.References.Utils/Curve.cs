using System.Collections.Generic;
using References.Attributes;

namespace Models.References.Utils;

[BinarySerializable]
public class Curve
{
	public IReadOnlyList<float> Points { get; }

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
