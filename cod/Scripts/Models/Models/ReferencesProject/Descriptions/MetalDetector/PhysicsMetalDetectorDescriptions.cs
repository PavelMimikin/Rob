using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Models.References.MetalDetector;

namespace Models.ReferencesProject.Descriptions.MetalDetector
{
	public static class PhysicsMetalDetectorDescriptions
	{
		private static readonly Enum<PhysicsMetalDetectorDescription> _enum;

		[CompilerGenerated]
		private static readonly PhysicsMetalDetectorDescription _003CMetalDetectorDescription1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly PhysicsMetalDetectorDescription _003CMetalDetectorDescription2_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly PhysicsMetalDetectorDescription _003CMetalDetectorDescription3_003Ek__BackingField;

		public static ReadOnlyEnum<PhysicsMetalDetectorDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static PhysicsMetalDetectorDescription MetalDetectorDescription1
		{
			[CompilerGenerated]
			get
			{
				return _003CMetalDetectorDescription1_003Ek__BackingField;
			}
		}

		public static PhysicsMetalDetectorDescription MetalDetectorDescription2
		{
			[CompilerGenerated]
			get
			{
				return _003CMetalDetectorDescription2_003Ek__BackingField;
			}
		}

		public static PhysicsMetalDetectorDescription MetalDetectorDescription3
		{
			[CompilerGenerated]
			get
			{
				return _003CMetalDetectorDescription3_003Ek__BackingField;
			}
		}

		private static PhysicsMetalDetectorDescription New(Vector3 detectAreaSize, IReadOnlyList<PhysicBoxDescription> colliders)
		{
			return null;
		}
	}
}
