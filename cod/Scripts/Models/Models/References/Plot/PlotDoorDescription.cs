using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using Models.References.Door;
using References.Attributes;

namespace Models.References.Plot
{
	[BinarySerializable]
	public class PlotDoorDescription
	{
		[CompilerGenerated]
		private readonly Func<DoorDescription> _003CDoorDescriptionFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CPosition_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Quaternion _003COrientation_003Ek__BackingField;

		[CompilerGenerated]
		private readonly DoorOpenDirection _003COpenDirection_003Ek__BackingField;

		public Func<DoorDescription> DoorDescriptionFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CDoorDescriptionFunc_003Ek__BackingField;
			}
		}

		public DoorDescription DoorDescription
		{
			get
			{
				return null;
			}
		}

		public Vector3 Position
		{
			[CompilerGenerated]
			get
			{
				return _003CPosition_003Ek__BackingField;
			}
		}

		public Quaternion Orientation
		{
			[CompilerGenerated]
			get
			{
				return _003COrientation_003Ek__BackingField;
			}
		}

		public DoorOpenDirection OpenDirection
		{
			[CompilerGenerated]
			get
			{
				return _003COpenDirection_003Ek__BackingField;
			}
		}

		public PlotDoorDescription(Func<DoorDescription> doorDescriptionFunc, Vector3 position, Quaternion orientation, DoorOpenDirection openDirection)
		{
		}
	}
}
