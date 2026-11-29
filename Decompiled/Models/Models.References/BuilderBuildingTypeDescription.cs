using Framework.Core.Identified;

namespace Models.References;

public class BuilderBuildingTypeDescription : Identified
{
	public static BuilderBuildingTypeDescription MainBuilding { get; }

	public static BuilderBuildingTypeDescription Outbuilding { get; }

	public static BuilderBuildingTypeDescription CompoundWall { get; }

	private BuilderBuildingTypeDescription(string id)
		: base(null)
	{
	}
}
