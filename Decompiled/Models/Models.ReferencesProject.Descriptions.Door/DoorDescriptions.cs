using System.Collections.Generic;
using System.Numerics;
using Framework.Replication.Enum;
using Models.MathUtils;
using Models.References.BreakableCollider;
using Models.References.Door;
using Models.References.Interact;

namespace Models.ReferencesProject.Descriptions.Door;

public static class DoorDescriptions
{
	private static readonly Enum<DoorDescription> _enum;

	public static ReadOnlyEnum<DoorDescription> Enum => null;

	public static DoorDescription DoorSingleGlass_01 { get; }

	public static DoorDescription DoorSingleMetal_01 { get; }

	public static DoorDescription DoorSingleMetal_02 { get; }

	public static DoorDescription DoorSingleMetal_03 { get; }

	public static DoorDescription DoorSingleMetal_05 { get; }

	public static DoorDescription DoorSingleMetal_06_Dark { get; }

	public static DoorDescription DoorSingleMetal_06_Light { get; }

	public static DoorDescription SectionalDoor_01 { get; }

	public static DoorDescription DoorSingleWooden_01 { get; }

	public static DoorDescription DoorSingleWooden_02 { get; }

	public static DoorDescription DoorSingleWooden_03 { get; }

	public static DoorDescription DoorKey { get; }

	public static DoorDescription DoorDoubleMetal_01 { get; }

	public static DoorDescription DoorDoubleMetal_02 { get; }

	public static DoorDescription DoorDoubleMetal_03 { get; }

	public static DoorDescription DoorDoubleMetal_05 { get; }

	public static DoorDescription DoorDoubleWooden_01 { get; }

	public static DoorDescription DoorDoubleGlass_01 { get; }

	public static DoorDescription BankStorageDoor { get; }

	public static DoorDescription DoorSingleGrid_01 { get; }

	public static DoorDescription DoorSingleGrid_02 { get; }

	public static DoorDescription DoorSingleGrid_02_Blue { get; }

	public static DoorDescription CompoundWallDoorSingleStone_01 { get; }

	public static DoorDescription CompoundWallDoorSingleMetal_01 { get; }

	public static DoorDescription SliderDoorTest { get; }

	public static DoorDescription WindowSingle_01 { get; }

	public static DoorDescription WindowDouble_01 { get; }

	public static DoorDescription WindowSliderSingle_01 { get; }

	public static DoorDescription WindowSliderSingle_02 { get; }

	public static DoorDescription DoorSingleMetal_02_Basement { get; }

	public static DoorDescription DoorTrailer { get; }

	public static DoorDescription DoorSingleGlass_02 { get; }

	public static DoorDescription DraftDoorDoubleContainer { get; }

	private static DoorContext CreateBankStorageDoorContext()
	{
		return null;
	}

	private static DoorContext CreateCompoundWallDoorSingleMetal_01Context()
	{
		return null;
	}

	private static DoorContext CreateCompoundWallDoorSingleStone_01Context()
	{
		return null;
	}

	private static DoorDescription New(string id, long unlockTime, long stateChangeCooldownTime, DoorContext context, int unlockCumulativePoints)
	{
		return null;
	}

	private static DoorDescription New(string id, long unlockTime, long stateChangeCooldownTime, IReadOnlyList<SwingDoorPartDescription> swingParts, IReadOnlyList<SlideDoorPartDescription> slideParts, int unlockCumulativePoints, OBB localOBBForOpenedForwardState, OBB localOBBForOpenedBackwardState, Vector3 interactPoint, InteractDescription interactDescription)
	{
		return null;
	}

	public static DoorPartDescription NewDoorPartDescription(Vector3 position, IReadOnlyList<DoorColliderDescription> colliders, IReadOnlyList<DoorBreakableColliderDescription> breakableColliders)
	{
		return null;
	}

	public static DoorBreakableColliderDescription NewDoorBreakableColliderDescription(string id, int index, int userType, float width, float height, float length, Vector3 localPosition, Quaternion localRotation, BreakableColliderDescription breakableColliderFunc)
	{
		return null;
	}

	private static DoorContext CreateDoorDoubleGlass_01Context()
	{
		return null;
	}

	private static DoorContext CreateDoorDoubleMetal_01Context()
	{
		return null;
	}

	private static DoorContext CreateDoorDoubleMetal_02Context()
	{
		return null;
	}

	private static DoorContext CreateDoorDoubleMetal_03Context()
	{
		return null;
	}

	private static DoorContext CreateDoorDoubleMetal_05Context()
	{
		return null;
	}

	private static DoorContext CreateDoorDoubleWooden_01Context()
	{
		return null;
	}

	private static DoorContext CreateDoorKeyContext()
	{
		return null;
	}

	private static DoorContext CreateDoorSingleGlass_01Context()
	{
		return null;
	}

	private static DoorContext CreateDoorSingleGlass_02Context()
	{
		return null;
	}

	private static DoorContext CreateDoorSingleGrid_01Context()
	{
		return null;
	}

	private static DoorContext CreateDoorSingleGrid_02Context()
	{
		return null;
	}

	private static DoorContext CreateDoorSingleMetal_01Context()
	{
		return null;
	}

	private static DoorContext CreateDoorSingleMetal_02Context()
	{
		return null;
	}

	private static DoorContext CreateDoorSingleMetal_02_BasementContext()
	{
		return null;
	}

	private static DoorContext CreateDoorSingleMetal_03Context()
	{
		return null;
	}

	private static DoorContext CreateDoorSingleMetal_05Context()
	{
		return null;
	}

	private static DoorContext CreateDoorSingleMetal_06_DarkContext()
	{
		return null;
	}

	private static DoorContext CreateDoorSingleMetal_06_LightContext()
	{
		return null;
	}

	private static DoorContext CreateDoorSingleWooden_01Context()
	{
		return null;
	}

	private static DoorContext CreateDoorSingleWooden_02Context()
	{
		return null;
	}

	private static DoorContext CreateDoorSingleWooden_03Context()
	{
		return null;
	}

	private static DoorContext CreateDoorTrailerContext()
	{
		return null;
	}

	private static DoorContext CreateDraftDoorDoubleContainerContext()
	{
		return null;
	}

	private static DoorContext CreateSectionalDoor_01Context()
	{
		return null;
	}

	private static DoorContext CreateSliderDoorTestContext()
	{
		return null;
	}

	private static DoorContext CreateWindowDouble_01Context()
	{
		return null;
	}

	private static DoorContext CreateWindowSingle_01Context()
	{
		return null;
	}

	private static DoorContext CreateWindowSliderSingle_01Context()
	{
		return null;
	}

	private static DoorContext CreateWindowSliderSingle_02Context()
	{
		return null;
	}
}
