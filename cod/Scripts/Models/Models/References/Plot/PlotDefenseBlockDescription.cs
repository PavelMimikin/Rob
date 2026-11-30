using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using Models.References.Builder;
using Models.References.Interact;
using References.Attributes;

namespace Models.References.Plot
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	[BinarySerializable]
	public class PlotDefenseBlockDescription
	{
		[CompilerGenerated]
		private readonly Func<PlotBuildingDefenseSettingsDescription> _003CDefenseSettingsFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CInteractPoint_003Ek__BackingField;

		[System.Runtime.CompilerServices.Nullable(2)]
		[CompilerGenerated]
		private readonly InteractDescription _003CInteractDescription_003Ek__BackingField;

		public Func<PlotBuildingDefenseSettingsDescription> DefenseSettingsFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CDefenseSettingsFunc_003Ek__BackingField;
			}
		}

		public PlotBuildingDefenseSettingsDescription DefenseSettings
		{
			get
			{
				return null;
			}
		}

		public Vector3 InteractPoint
		{
			[CompilerGenerated]
			get
			{
				return _003CInteractPoint_003Ek__BackingField;
			}
		}

		[System.Runtime.CompilerServices.Nullable(2)]
		public InteractDescription InteractDescription
		{
			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			get
			{
				return _003CInteractDescription_003Ek__BackingField;
			}
		}

		public PlotDefenseBlockDescription(Func<PlotBuildingDefenseSettingsDescription> defenseSettingsFunc, Vector3 interactPoint, [System.Runtime.CompilerServices.Nullable(2)] InteractDescription interactDescription)
		{
		}
	}
}
