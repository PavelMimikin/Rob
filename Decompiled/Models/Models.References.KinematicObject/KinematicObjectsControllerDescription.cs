using System;
using System.Collections.Generic;
using Models.References.DamageZone;
using Models.References.Interact;
using References.Attributes;

namespace Models.References.KinematicObject;

[BinarySerializable]
public class KinematicObjectsControllerDescription
{
	public KinematicObjectDescription[] KinematicObjectsArray;

	public KinematicObjectMovementDescription[] KinematicObjectsMovementArray;

	public IReadOnlyDictionary<int, DamageZoneDescription> KinematicObjectsDamageZones;

	public ReadOnlySpan<KinematicObjectDescription> KinematicObjects
	{
		get
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default;
		}
	}

	public ReadOnlySpan<KinematicObjectMovementDescription> KinematicObjectsMovement
	{
		get
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default;
		}
	}

	public long StateChangeDuration { get; }

	public long StateChangeCooldown { get; }

	public bool HasStateChangeCooldown => false;

	public Func<KinematicObjectMovementStateDescription> StartStateFunc { get; }

	public KinematicObjectMovementStateDescription StartState => null;

	public bool InstantReset { get; }

	public bool CanUseCharacterDistantStateChange => false;

	public InteractDescription? CharacterInteractDescription { get; }

	public bool CanUseVehicleDistantStateChange => false;

	public InteractDescription? VehicleInteractDescription { get; }

	public Lazy<HashSet<KinematicObjectMovementStateDescription>> SearchObstaclesTransitionsLazy { get; }

	public HashSet<KinematicObjectMovementStateDescription> SearchObstaclesTransitions => null;

	public KinematicObjectsControllerDescription(KinematicObjectDescription[] kinematicObjectsArray, KinematicObjectMovementDescription[] kinematicObjectsMovementArray, IReadOnlyDictionary<int, DamageZoneDescription> kinematicObjectsDamageZones, long stateChangeDuration, long stateChangeCooldown, Func<KinematicObjectMovementStateDescription> startStateFunc, bool instantReset, InteractDescription? characterInteractDescription, InteractDescription? vehicleInteractDescription, Lazy<HashSet<KinematicObjectMovementStateDescription>> searchObstaclesTransitionsLazy)
	{
	}

	public static KinematicObjectsControllerDescription New(KinematicObjectDescription[] kinematicObjectsArray, KinematicObjectMovementDescription[] kinematicObjectsMovementArray, long stateChangeDuration, long stateChangeCooldown, KinematicObjectMovementStateDescription startState, bool instantReset, InteractDescription? characterInteractDescription, InteractDescription? vehicleInteractDescription, HashSet<KinematicObjectMovementStateDescription> searchObstaclesTransitions)
	{
		return null;
	}

	public static KinematicObjectsControllerDescription New(KinematicObjectDescription[] kinematicObjectsArray, KinematicObjectMovementDescription[] kinematicObjectsMovementArray, IReadOnlyDictionary<int, DamageZoneDescription> kinematicObjectsDamageZones, long stateChangeDuration, long stateChangeCooldown, KinematicObjectMovementStateDescription startState, bool instantReset, InteractDescription? characterInteractDescription, InteractDescription? vehicleInteractDescription, HashSet<KinematicObjectMovementStateDescription> searchObstaclesTransitions)
	{
		return null;
	}
}
