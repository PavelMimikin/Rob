using System;
using System.Runtime.CompilerServices;
using Models.References.Builder;
using Models.References.FirstAidCabinet;
using References.Attributes;

namespace Models.References.Plot
{
	[BinarySerializable]
	public class PlotBuildingConfig
	{
		[CompilerGenerated]
		private readonly int _003CMaxDefensePoints_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ExpiringResourceDescription _003CChangeBuildingExpiringResource_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ExpiringResourceDescription _003CChangeFurnitureExpiringResource_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<FirstAidCabinetDescription> _003CBuiltInFirstAidCabinetFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<MainBuildingDescription> _003CStartMainBuildingFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<CompoundWallDescription> _003CStartCompoundWallFunc_003Ek__BackingField;

		public int MaxDefensePoints
		{
			[CompilerGenerated]
			get
			{
				return _003CMaxDefensePoints_003Ek__BackingField;
			}
		}

		public FirstAidCabinetDescription BuiltInFirstAidCabinet
		{
			get
			{
				return null;
			}
		}

		public MainBuildingDescription StartMainBuilding
		{
			get
			{
				return null;
			}
		}

		public CompoundWallDescription StartCompoundWall
		{
			get
			{
				return null;
			}
		}

		public ExpiringResourceDescription ChangeBuildingExpiringResource
		{
			[CompilerGenerated]
			get
			{
				return _003CChangeBuildingExpiringResource_003Ek__BackingField;
			}
		}

		public ExpiringResourceDescription ChangeFurnitureExpiringResource
		{
			[CompilerGenerated]
			get
			{
				return _003CChangeFurnitureExpiringResource_003Ek__BackingField;
			}
		}

		public Func<FirstAidCabinetDescription> BuiltInFirstAidCabinetFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CBuiltInFirstAidCabinetFunc_003Ek__BackingField;
			}
		}

		public Func<MainBuildingDescription> StartMainBuildingFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CStartMainBuildingFunc_003Ek__BackingField;
			}
		}

		public Func<CompoundWallDescription> StartCompoundWallFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CStartCompoundWallFunc_003Ek__BackingField;
			}
		}

		public PlotBuildingConfig(int maxDefensePoints, Func<FirstAidCabinetDescription> builtInFirstAidCabinetFunc, Func<MainBuildingDescription> startMainBuildingFunc, Func<CompoundWallDescription> startCompoundWallFunc, ExpiringResourceDescription changeBuildingExpiringResource, ExpiringResourceDescription changeFurnitureExpiringResource)
		{
		}
	}
}
