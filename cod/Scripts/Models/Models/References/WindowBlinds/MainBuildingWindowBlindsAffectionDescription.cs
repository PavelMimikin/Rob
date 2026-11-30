using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Models.References.Door;
using References.Attributes;

namespace Models.References.WindowBlinds
{
	[BinarySerializable]
	public class MainBuildingWindowBlindsAffectionDescription
	{
		[CompilerGenerated]
		private readonly Lazy<IReadOnlyList<MainBuildingDoorSlotDescription>> _003CDoorsLazy_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyList<int> _003CStaticColliders_003Ek__BackingField;

		public Lazy<IReadOnlyList<MainBuildingDoorSlotDescription>> DoorsLazy
		{
			[CompilerGenerated]
			get
			{
				return _003CDoorsLazy_003Ek__BackingField;
			}
		}

		public IReadOnlyList<MainBuildingDoorSlotDescription> Doors
		{
			get
			{
				return null;
			}
		}

		public IReadOnlyList<int> StaticColliders
		{
			[CompilerGenerated]
			get
			{
				return _003CStaticColliders_003Ek__BackingField;
			}
		}

		public MainBuildingWindowBlindsAffectionDescription(Lazy<IReadOnlyList<MainBuildingDoorSlotDescription>> doorsLazy, IReadOnlyList<int> staticColliders)
		{
		}

		public static MainBuildingWindowBlindsAffectionDescription New(IReadOnlyList<MainBuildingDoorSlotDescription> doors, IReadOnlyList<int> staticColliders)
		{
			return null;
		}
	}
}
