using System.Numerics;
using System.Runtime.CompilerServices;
using Models.References.Interact;
using References.Attributes;

namespace Models.References.Plot
{
	[BinarySerializable]
	public class PlotLaunderingCableDescription
	{
		[CompilerGenerated]
		private readonly Vector3 _003CInteractPoint_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InteractDescription _003CInteractDescription_003Ek__BackingField;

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

		public PlotLaunderingCableDescription(Vector3 interactPoint, InteractDescription interactDescription)
		{
		}
	}
}
