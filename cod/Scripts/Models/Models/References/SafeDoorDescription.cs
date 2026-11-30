using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using Models.References.Interact;
using Models.References.KinematicObject;
using References.Attributes;

namespace Models.References
{
	[BinarySerializable]
	public class SafeDoorDescription
	{
		[CompilerGenerated]
		private readonly int _003CEntityId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CPosition_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CUnlockTime_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<KinematicObjectsControllerEntityDescription> _003CKinematicObjectsControllerFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003COpenDelayTime_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CCloseDelayTime_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InteractDescription _003CInteractDescription_003Ek__BackingField;

		public int EntityId
		{
			[CompilerGenerated]
			get
			{
				return _003CEntityId_003Ek__BackingField;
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

		public long UnlockTime
		{
			[CompilerGenerated]
			get
			{
				return _003CUnlockTime_003Ek__BackingField;
			}
		}

		public Func<KinematicObjectsControllerEntityDescription> KinematicObjectsControllerFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CKinematicObjectsControllerFunc_003Ek__BackingField;
			}
		}

		public KinematicObjectsControllerEntityDescription KinematicObjectsController
		{
			get
			{
				return null;
			}
		}

		public long OpenDelayTime
		{
			[CompilerGenerated]
			get
			{
				return _003COpenDelayTime_003Ek__BackingField;
			}
		}

		public long CloseDelayTime
		{
			[CompilerGenerated]
			get
			{
				return _003CCloseDelayTime_003Ek__BackingField;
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

		public SafeDoorDescription(int entityId, Vector3 position, long unlockTime, Func<KinematicObjectsControllerEntityDescription> kinematicObjectsControllerFunc, long openDelayTime, long closeDelayTime, InteractDescription interactDescription)
		{
		}

		public static SafeDoorDescription New(int entityId, Vector3 position, long unlockTime, KinematicObjectsControllerEntityDescription kinematicObjectsController, long openDelayTime, long closeDelayTime, InteractDescription interactDescription)
		{
			return null;
		}
	}
}
