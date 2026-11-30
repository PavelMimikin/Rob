using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.MetalDetector
{
	[BinarySerializable]
	public class LocationMetalDetectorDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly int _003CEntityId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<MetalDetectorDescription> _003CDescriptionFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CPosition_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Quaternion _003CRotation_003Ek__BackingField;

		public int EntityId
		{
			[CompilerGenerated]
			get
			{
				return _003CEntityId_003Ek__BackingField;
			}
		}

		public Func<MetalDetectorDescription> DescriptionFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CDescriptionFunc_003Ek__BackingField;
			}
		}

		public MetalDetectorDescription Description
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

		public Quaternion Rotation
		{
			[CompilerGenerated]
			get
			{
				return _003CRotation_003Ek__BackingField;
			}
		}

		public LocationMetalDetectorDescription(string id, int index, int entityId, Func<MetalDetectorDescription> descriptionFunc, Vector3 position, Quaternion rotation)
			: base(null, 0)
		{
		}

		public static LocationMetalDetectorDescription New(string id, int index, int entityId, MetalDetectorDescription description, Vector3 position, Quaternion rotation)
		{
			return null;
		}
	}
}
