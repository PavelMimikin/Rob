using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References.Tattoo
{
	[BinarySerializable]
	public class TattooGradeConfig
	{
		[CompilerGenerated]
		private readonly int _003CMaxGradesCount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CDefaultGrade_003Ek__BackingField;

		public int MaxGradesCount
		{
			[CompilerGenerated]
			get
			{
				return _003CMaxGradesCount_003Ek__BackingField;
			}
		}

		public int DefaultGrade
		{
			[CompilerGenerated]
			get
			{
				return _003CDefaultGrade_003Ek__BackingField;
			}
		}

		public TattooGradeConfig(int maxGradesCount, int defaultGrade)
		{
		}
	}
}
