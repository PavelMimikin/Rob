using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Framework.Replication.EnumItem;
using Models.References.Inventory;
using References.Attributes;

namespace Models.References.Container
{
	[BinarySerializable]
	public class ContainerDescription : EnumItem
	{
		[CompilerGenerated]
		private readonly Func<ContainerTypeDescription> _003CTypeFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<ContainerDrillDescription> _003CDrillFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CUnlockTime_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Lazy<IReadOnlyDictionary<CumulativeItemTypeDescription, int>> _003CPointsByCumulativeItem_003Ek__BackingField;

		public Func<ContainerTypeDescription> TypeFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CTypeFunc_003Ek__BackingField;
			}
		}

		public ContainerTypeDescription Type
		{
			get
			{
				return null;
			}
		}

		public Func<ContainerDrillDescription> DrillFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CDrillFunc_003Ek__BackingField;
			}
		}

		public ContainerDrillDescription Drill
		{
			get
			{
				return null;
			}
		}

		public long UnlockTime
		{
			[CompilerGenerated]
			get
			{
				return _003CUnlockTime_003Ek__BackingField;
			}
		}

		public Lazy<IReadOnlyDictionary<CumulativeItemTypeDescription, int>> PointsByCumulativeItem
		{
			[CompilerGenerated]
			get
			{
				return _003CPointsByCumulativeItem_003Ek__BackingField;
			}
		}

		public ContainerDescription(string id, int index, Func<ContainerTypeDescription> typeFunc, Func<ContainerDrillDescription> drillFunc, long unlockTime, Lazy<IReadOnlyDictionary<CumulativeItemTypeDescription, int>> pointsByCumulativeItem)
			: base(null, 0)
		{
		}
	}
}
