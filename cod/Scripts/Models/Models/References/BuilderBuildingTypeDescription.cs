using System.Runtime.CompilerServices;
using Framework.Core.Identified;

namespace Models.References
{
	public class BuilderBuildingTypeDescription : Identified
	{
		[CompilerGenerated]
		private static readonly BuilderBuildingTypeDescription _003CMainBuilding_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BuilderBuildingTypeDescription _003COutbuilding_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BuilderBuildingTypeDescription _003CCompoundWall_003Ek__BackingField;

		public static BuilderBuildingTypeDescription MainBuilding
		{
			[CompilerGenerated]
			get
			{
				return _003CMainBuilding_003Ek__BackingField;
			}
		}

		public static BuilderBuildingTypeDescription Outbuilding
		{
			[CompilerGenerated]
			get
			{
				return _003COutbuilding_003Ek__BackingField;
			}
		}

		public static BuilderBuildingTypeDescription CompoundWall
		{
			[CompilerGenerated]
			get
			{
				return _003CCompoundWall_003Ek__BackingField;
			}
		}

		private BuilderBuildingTypeDescription(string id)
			: base(null)
		{
		}
	}
}
