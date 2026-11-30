using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Models.References.DamageZone;
using Models.References.Interact;
using References.Attributes;

namespace Models.References.KinematicObject
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	[BinarySerializable]
	public class KinematicObjectsControllerDescription
	{
		public KinematicObjectDescription[] KinematicObjectsArray;

		public KinematicObjectMovementDescription[] KinematicObjectsMovementArray;

		public IReadOnlyDictionary<int, DamageZoneDescription> KinematicObjectsDamageZones;

		[CompilerGenerated]
		private readonly long _003CStateChangeDuration_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CStateChangeCooldown_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<KinematicObjectMovementStateDescription> _003CStartStateFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CInstantReset_003Ek__BackingField;

		[System.Runtime.CompilerServices.Nullable(2)]
		[CompilerGenerated]
		private readonly InteractDescription _003CCharacterInteractDescription_003Ek__BackingField;

		[System.Runtime.CompilerServices.Nullable(2)]
		[CompilerGenerated]
		private readonly InteractDescription _003CVehicleInteractDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Lazy<HashSet<KinematicObjectMovementStateDescription>> _003CSearchObstaclesTransitionsLazy_003Ek__BackingField;

		[System.Runtime.CompilerServices.Nullable(new byte[] { 0, 1 })]
		public ReadOnlySpan<KinematicObjectDescription> KinematicObjects
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(ReadOnlySpan<KinematicObjectDescription>);
			}
		}

		[System.Runtime.CompilerServices.Nullable(new byte[] { 0, 1 })]
		public ReadOnlySpan<KinematicObjectMovementDescription> KinematicObjectsMovement
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(ReadOnlySpan<KinematicObjectMovementDescription>);
			}
		}

		public long StateChangeDuration
		{
			[CompilerGenerated]
			get
			{
				return _003CStateChangeDuration_003Ek__BackingField;
			}
		}

		public long StateChangeCooldown
		{
			[CompilerGenerated]
			get
			{
				return _003CStateChangeCooldown_003Ek__BackingField;
			}
		}

		public bool HasStateChangeCooldown
		{
			get
			{
				return false;
			}
		}

		public Func<KinematicObjectMovementStateDescription> StartStateFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CStartStateFunc_003Ek__BackingField;
			}
		}

		public KinematicObjectMovementStateDescription StartState
		{
			get
			{
				return null;
			}
		}

		public bool InstantReset
		{
			[CompilerGenerated]
			get
			{
				return _003CInstantReset_003Ek__BackingField;
			}
		}

		public bool CanUseCharacterDistantStateChange
		{
			get
			{
				return false;
			}
		}

		[System.Runtime.CompilerServices.Nullable(2)]
		public InteractDescription CharacterInteractDescription
		{
			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			get
			{
				return _003CCharacterInteractDescription_003Ek__BackingField;
			}
		}

		public bool CanUseVehicleDistantStateChange
		{
			get
			{
				return false;
			}
		}

		[System.Runtime.CompilerServices.Nullable(2)]
		public InteractDescription VehicleInteractDescription
		{
			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			get
			{
				return _003CVehicleInteractDescription_003Ek__BackingField;
			}
		}

		public Lazy<HashSet<KinematicObjectMovementStateDescription>> SearchObstaclesTransitionsLazy
		{
			[CompilerGenerated]
			get
			{
				return _003CSearchObstaclesTransitionsLazy_003Ek__BackingField;
			}
		}

		public HashSet<KinematicObjectMovementStateDescription> SearchObstaclesTransitions
		{
			get
			{
				return null;
			}
		}

		public KinematicObjectsControllerDescription(KinematicObjectDescription[] kinematicObjectsArray, KinematicObjectMovementDescription[] kinematicObjectsMovementArray, IReadOnlyDictionary<int, DamageZoneDescription> kinematicObjectsDamageZones, long stateChangeDuration, long stateChangeCooldown, Func<KinematicObjectMovementStateDescription> startStateFunc, bool instantReset, [System.Runtime.CompilerServices.Nullable(2)] InteractDescription characterInteractDescription, [System.Runtime.CompilerServices.Nullable(2)] InteractDescription vehicleInteractDescription, Lazy<HashSet<KinematicObjectMovementStateDescription>> searchObstaclesTransitionsLazy)
		{
		}

		public static KinematicObjectsControllerDescription New(KinematicObjectDescription[] kinematicObjectsArray, KinematicObjectMovementDescription[] kinematicObjectsMovementArray, long stateChangeDuration, long stateChangeCooldown, KinematicObjectMovementStateDescription startState, bool instantReset, [System.Runtime.CompilerServices.Nullable(2)] InteractDescription characterInteractDescription, [System.Runtime.CompilerServices.Nullable(2)] InteractDescription vehicleInteractDescription, HashSet<KinematicObjectMovementStateDescription> searchObstaclesTransitions)
		{
			return null;
		}

		public static KinematicObjectsControllerDescription New(KinematicObjectDescription[] kinematicObjectsArray, KinematicObjectMovementDescription[] kinematicObjectsMovementArray, IReadOnlyDictionary<int, DamageZoneDescription> kinematicObjectsDamageZones, long stateChangeDuration, long stateChangeCooldown, KinematicObjectMovementStateDescription startState, bool instantReset, [System.Runtime.CompilerServices.Nullable(2)] InteractDescription characterInteractDescription, [System.Runtime.CompilerServices.Nullable(2)] InteractDescription vehicleInteractDescription, HashSet<KinematicObjectMovementStateDescription> searchObstaclesTransitions)
		{
			return null;
		}
	}
}
