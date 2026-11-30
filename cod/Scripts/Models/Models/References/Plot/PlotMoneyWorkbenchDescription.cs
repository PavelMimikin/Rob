using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using Models.References.Interact;
using Models.References.MoneyWorkbench;
using References.Attributes;

namespace Models.References.Plot
{
	[BinarySerializable]
	public class PlotMoneyWorkbenchDescription
	{
		[CompilerGenerated]
		private readonly Func<MoneyWorkbenchDescription> _003CDescriptionFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CPosition_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Quaternion _003COrientation_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CInteractPoint_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InteractDescription _003CInteractDescription_003Ek__BackingField;

		public Func<MoneyWorkbenchDescription> DescriptionFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CDescriptionFunc_003Ek__BackingField;
			}
		}

		public MoneyWorkbenchDescription Description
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

		public Vector3 InteractPoint
		{
			[CompilerGenerated]
			get
			{
				return _003CInteractPoint_003Ek__BackingField;
			}
		}

		public InteractDescription InteractDescription
		{
			[CompilerGenerated]
			get
			{
				return _003CInteractDescription_003Ek__BackingField;
			}
		}

		public PlotMoneyWorkbenchDescription(Func<MoneyWorkbenchDescription> descriptionFunc, Vector3 position, Quaternion orientation, Vector3 interactPoint, InteractDescription interactDescription)
		{
		}

		public static PlotMoneyWorkbenchDescription New(MoneyWorkbenchDescription description, Vector3 position, Quaternion orientation, Vector3 interactPoint, InteractDescription interactDescription)
		{
			return null;
		}
	}
}
