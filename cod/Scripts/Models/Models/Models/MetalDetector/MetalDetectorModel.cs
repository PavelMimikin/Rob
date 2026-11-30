using System.Runtime.CompilerServices;
using Models.Data;
using Models.Models.MetalDetectorDestroy;
using Models.Models.MetalDetectorInitialize;
using Models.Models.PrimitiveModel;
using Models.Physics.PhysicsBodies;
using Models.References.MetalDetector;

namespace Models.Models.MetalDetector
{
	public class MetalDetectorModel
	{
		[CompilerGenerated]
		private readonly int _003CId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly LocationMetalDetectorDescription _003CDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<bool> _003CIsSignal_003Ek__BackingField;

		[CompilerGenerated]
		private readonly MetalDetectorInitializeModel _003CMetalDetectorInitializeModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly MetalDetectorDestroyModel _003CMetalDetectorDestroyModel_003Ek__BackingField;

		public int Id
		{
			[CompilerGenerated]
			get
			{
				return _003CId_003Ek__BackingField;
			}
		}

		public PhysicsBodyId DetectAreaBodyId { get; set; }

		public LocationMetalDetectorDescription Description
		{
			[CompilerGenerated]
			get
			{
				return _003CDescription_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<bool> IsSignal
		{
			[CompilerGenerated]
			get
			{
				return _003CIsSignal_003Ek__BackingField;
			}
		}

		public MetalDetectorInitializeModel MetalDetectorInitializeModel
		{
			[CompilerGenerated]
			get
			{
				return _003CMetalDetectorInitializeModel_003Ek__BackingField;
			}
		}

		public MetalDetectorDestroyModel MetalDetectorDestroyModel
		{
			[CompilerGenerated]
			get
			{
				return _003CMetalDetectorDestroyModel_003Ek__BackingField;
			}
		}

		public MetalDetectorModel(int id, MetalDetectorData data)
		{
		}
	}
}
