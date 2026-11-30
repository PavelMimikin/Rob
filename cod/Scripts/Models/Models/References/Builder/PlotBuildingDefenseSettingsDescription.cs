using System;
using System.Runtime.CompilerServices;
using Models.References.DefenseBlock;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Builder
{
	[BinarySerializable]
	public class PlotBuildingDefenseSettingsDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly bool _003CCanBeRaided_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<DefenseBlockDescription> _003CDefenseBlockFunc_003Ek__BackingField;

		public bool CanBeRaided
		{
			[CompilerGenerated]
			get
			{
				return _003CCanBeRaided_003Ek__BackingField;
			}
		}

		public DefenseBlockDescription DefenseBlock
		{
			get
			{
				return null;
			}
		}

		public Func<DefenseBlockDescription> DefenseBlockFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CDefenseBlockFunc_003Ek__BackingField;
			}
		}

		public PlotBuildingDefenseSettingsDescription(string id, int index, bool canBeRaided, Func<DefenseBlockDescription> defenseBlockFunc)
			: base(null, 0)
		{
		}
	}
}
