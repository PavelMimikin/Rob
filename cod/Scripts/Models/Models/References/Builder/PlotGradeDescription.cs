using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Framework.Replication.EnumItem;
using Models.References.Plot;

namespace Models.References.Builder
{
	public class PlotGradeDescription : EnumItem
	{
		private static readonly Enum<PlotGradeDescription> _enum;

		[CompilerGenerated]
		private readonly int _003CGridBorderSize_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PlotSchemeDescription _003CScheme_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly PlotGradeDescription _003CGrade3_003Ek__BackingField;

		public static readonly PlotGradeDescription StartGrade;

		public static ReadOnlyEnum<PlotGradeDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public int GridBorderSize
		{
			[CompilerGenerated]
			get
			{
				return _003CGridBorderSize_003Ek__BackingField;
			}
		}

		public PlotSchemeDescription Scheme
		{
			[CompilerGenerated]
			get
			{
				return _003CScheme_003Ek__BackingField;
			}
		}

		public static PlotGradeDescription Grade3
		{
			[CompilerGenerated]
			get
			{
				return _003CGrade3_003Ek__BackingField;
			}
		}

		private PlotGradeDescription(string id, int gridBorderSize, PlotSchemeDescription scheme)
			: base(null, 0)
		{
		}
	}
}
