using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References.PlotContainers
{
	[BinarySerializable]
	public class PlotContainerSlotDescription
	{
		[CompilerGenerated]
		private readonly Func<PlotContainerContextDescription> _003CContainerFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CPosition_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Quaternion _003COrientation_003Ek__BackingField;

		public Func<PlotContainerContextDescription> ContainerFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CContainerFunc_003Ek__BackingField;
			}
		}

		public PlotContainerContextDescription Container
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

		public PlotContainerSlotDescription(Func<PlotContainerContextDescription> containerFunc, Vector3 position, Quaternion orientation)
		{
		}

		public static PlotContainerSlotDescription New(PlotContainerContextDescription container, Vector3 position, Quaternion orientation)
		{
			return null;
		}
	}
}
