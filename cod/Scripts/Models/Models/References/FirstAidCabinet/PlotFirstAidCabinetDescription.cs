using System;
using System.Runtime.CompilerServices;
using Models.References.Location;
using References.Attributes;

namespace Models.References.FirstAidCabinet
{
	[BinarySerializable]
	public class PlotFirstAidCabinetDescription
	{
		[CompilerGenerated]
		private readonly Func<FirstAidCabinetSlotDescription> _003CSlotDescriptionFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly OrientedPoint _003CPosition_003Ek__BackingField;

		[CompilerGenerated]
		private readonly OrientedPoint _003CPlayerSpawnPoint_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CIsBuiltIn_003Ek__BackingField;

		public Func<FirstAidCabinetSlotDescription> SlotDescriptionFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CSlotDescriptionFunc_003Ek__BackingField;
			}
		}

		public OrientedPoint Position
		{
			[CompilerGenerated]
			get
			{
				return _003CPosition_003Ek__BackingField;
			}
		}

		public OrientedPoint PlayerSpawnPoint
		{
			[CompilerGenerated]
			get
			{
				return _003CPlayerSpawnPoint_003Ek__BackingField;
			}
		}

		public FirstAidCabinetSlotDescription SlotDescription
		{
			get
			{
				return null;
			}
		}

		public bool IsBuiltIn
		{
			[CompilerGenerated]
			get
			{
				return _003CIsBuiltIn_003Ek__BackingField;
			}
		}

		public PlotFirstAidCabinetDescription(Func<FirstAidCabinetSlotDescription> slotDescriptionFunc, OrientedPoint position, OrientedPoint playerSpawnPoint, bool isBuiltIn)
		{
		}
	}
}
