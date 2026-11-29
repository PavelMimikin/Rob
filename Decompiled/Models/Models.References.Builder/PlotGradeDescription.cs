using Framework.Replication.Enum;
using Framework.Replication.EnumItem;
using Models.References.Plot;

namespace Models.References.Builder;

public class PlotGradeDescription : EnumItem
{
	private static readonly Enum<PlotGradeDescription> _enum;

	public static readonly PlotGradeDescription StartGrade;

	public static ReadOnlyEnum<PlotGradeDescription> Enum => null;

	public int GridBorderSize { get; }

	public PlotSchemeDescription Scheme { get; }

	public static PlotGradeDescription Grade3 { get; }

	private PlotGradeDescription(string id, int gridBorderSize, PlotSchemeDescription scheme)
		: base(null, 0)
	{
	}
}
