using References.Attributes;

namespace Models.References.Tattoo;

[BinarySerializable]
public class TattooGradeConfig
{
	public int MaxGradesCount { get; }

	public int DefaultGrade { get; }

	public TattooGradeConfig(int maxGradesCount, int defaultGrade)
	{
	}
}
