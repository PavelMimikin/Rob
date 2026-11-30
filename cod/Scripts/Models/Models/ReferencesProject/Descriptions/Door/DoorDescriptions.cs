using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Models.MathUtils;
using Models.References.BreakableCollider;
using Models.References.Door;
using Models.References.Interact;

namespace Models.ReferencesProject.Descriptions.Door
{
	public static class DoorDescriptions
	{
		private static readonly Enum<DoorDescription> _enum;

		[CompilerGenerated]
		private static readonly DoorDescription _003CDoorSingleGlass_01_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly DoorDescription _003CDoorSingleMetal_01_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly DoorDescription _003CDoorSingleMetal_02_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly DoorDescription _003CDoorSingleMetal_03_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly DoorDescription _003CDoorSingleMetal_05_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly DoorDescription _003CDoorSingleMetal_06_Dark_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly DoorDescription _003CDoorSingleMetal_06_Light_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly DoorDescription _003CSectionalDoor_01_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly DoorDescription _003CDoorSingleWooden_01_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly DoorDescription _003CDoorSingleWooden_02_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly DoorDescription _003CDoorSingleWooden_03_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly DoorDescription _003CDoorKey_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly DoorDescription _003CDoorDoubleMetal_01_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly DoorDescription _003CDoorDoubleMetal_02_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly DoorDescription _003CDoorDoubleMetal_03_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly DoorDescription _003CDoorDoubleMetal_05_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly DoorDescription _003CDoorDoubleWooden_01_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly DoorDescription _003CDoorDoubleGlass_01_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly DoorDescription _003CBankStorageDoor_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly DoorDescription _003CDoorSingleGrid_01_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly DoorDescription _003CDoorSingleGrid_02_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly DoorDescription _003CDoorSingleGrid_02_Blue_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly DoorDescription _003CCompoundWallDoorSingleStone_01_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly DoorDescription _003CCompoundWallDoorSingleMetal_01_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly DoorDescription _003CSliderDoorTest_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly DoorDescription _003CWindowSingle_01_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly DoorDescription _003CWindowDouble_01_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly DoorDescription _003CWindowSliderSingle_01_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly DoorDescription _003CWindowSliderSingle_02_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly DoorDescription _003CDoorSingleMetal_02_Basement_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly DoorDescription _003CDoorTrailer_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly DoorDescription _003CDoorSingleGlass_02_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly DoorDescription _003CDraftDoorDoubleContainer_003Ek__BackingField;

		public static ReadOnlyEnum<DoorDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static DoorDescription DoorSingleGlass_01
		{
			[CompilerGenerated]
			get
			{
				return _003CDoorSingleGlass_01_003Ek__BackingField;
			}
		}

		public static DoorDescription DoorSingleMetal_01
		{
			[CompilerGenerated]
			get
			{
				return _003CDoorSingleMetal_01_003Ek__BackingField;
			}
		}

		public static DoorDescription DoorSingleMetal_02
		{
			[CompilerGenerated]
			get
			{
				return _003CDoorSingleMetal_02_003Ek__BackingField;
			}
		}

		public static DoorDescription DoorSingleMetal_03
		{
			[CompilerGenerated]
			get
			{
				return _003CDoorSingleMetal_03_003Ek__BackingField;
			}
		}

		public static DoorDescription DoorSingleMetal_05
		{
			[CompilerGenerated]
			get
			{
				return _003CDoorSingleMetal_05_003Ek__BackingField;
			}
		}

		public static DoorDescription DoorSingleMetal_06_Dark
		{
			[CompilerGenerated]
			get
			{
				return _003CDoorSingleMetal_06_Dark_003Ek__BackingField;
			}
		}

		public static DoorDescription DoorSingleMetal_06_Light
		{
			[CompilerGenerated]
			get
			{
				return _003CDoorSingleMetal_06_Light_003Ek__BackingField;
			}
		}

		public static DoorDescription SectionalDoor_01
		{
			[CompilerGenerated]
			get
			{
				return _003CSectionalDoor_01_003Ek__BackingField;
			}
		}

		public static DoorDescription DoorSingleWooden_01
		{
			[CompilerGenerated]
			get
			{
				return _003CDoorSingleWooden_01_003Ek__BackingField;
			}
		}

		public static DoorDescription DoorSingleWooden_02
		{
			[CompilerGenerated]
			get
			{
				return _003CDoorSingleWooden_02_003Ek__BackingField;
			}
		}

		public static DoorDescription DoorSingleWooden_03
		{
			[CompilerGenerated]
			get
			{
				return _003CDoorSingleWooden_03_003Ek__BackingField;
			}
		}

		public static DoorDescription DoorKey
		{
			[CompilerGenerated]
			get
			{
				return _003CDoorKey_003Ek__BackingField;
			}
		}

		public static DoorDescription DoorDoubleMetal_01
		{
			[CompilerGenerated]
			get
			{
				return _003CDoorDoubleMetal_01_003Ek__BackingField;
			}
		}

		public static DoorDescription DoorDoubleMetal_02
		{
			[CompilerGenerated]
			get
			{
				return _003CDoorDoubleMetal_02_003Ek__BackingField;
			}
		}

		public static DoorDescription DoorDoubleMetal_03
		{
			[CompilerGenerated]
			get
			{
				return _003CDoorDoubleMetal_03_003Ek__BackingField;
			}
		}

		public static DoorDescription DoorDoubleMetal_05
		{
			[CompilerGenerated]
			get
			{
				return _003CDoorDoubleMetal_05_003Ek__BackingField;
			}
		}

		public static DoorDescription DoorDoubleWooden_01
		{
			[CompilerGenerated]
			get
			{
				return _003CDoorDoubleWooden_01_003Ek__BackingField;
			}
		}

		public static DoorDescription DoorDoubleGlass_01
		{
			[CompilerGenerated]
			get
			{
				return _003CDoorDoubleGlass_01_003Ek__BackingField;
			}
		}

		public static DoorDescription BankStorageDoor
		{
			[CompilerGenerated]
			get
			{
				return _003CBankStorageDoor_003Ek__BackingField;
			}
		}

		public static DoorDescription DoorSingleGrid_01
		{
			[CompilerGenerated]
			get
			{
				return _003CDoorSingleGrid_01_003Ek__BackingField;
			}
		}

		public static DoorDescription DoorSingleGrid_02
		{
			[CompilerGenerated]
			get
			{
				return _003CDoorSingleGrid_02_003Ek__BackingField;
			}
		}

		public static DoorDescription DoorSingleGrid_02_Blue
		{
			[CompilerGenerated]
			get
			{
				return _003CDoorSingleGrid_02_Blue_003Ek__BackingField;
			}
		}

		public static DoorDescription CompoundWallDoorSingleStone_01
		{
			[CompilerGenerated]
			get
			{
				return _003CCompoundWallDoorSingleStone_01_003Ek__BackingField;
			}
		}

		public static DoorDescription CompoundWallDoorSingleMetal_01
		{
			[CompilerGenerated]
			get
			{
				return _003CCompoundWallDoorSingleMetal_01_003Ek__BackingField;
			}
		}

		public static DoorDescription SliderDoorTest
		{
			[CompilerGenerated]
			get
			{
				return _003CSliderDoorTest_003Ek__BackingField;
			}
		}

		public static DoorDescription WindowSingle_01
		{
			[CompilerGenerated]
			get
			{
				return _003CWindowSingle_01_003Ek__BackingField;
			}
		}

		public static DoorDescription WindowDouble_01
		{
			[CompilerGenerated]
			get
			{
				return _003CWindowDouble_01_003Ek__BackingField;
			}
		}

		public static DoorDescription WindowSliderSingle_01
		{
			[CompilerGenerated]
			get
			{
				return _003CWindowSliderSingle_01_003Ek__BackingField;
			}
		}

		public static DoorDescription WindowSliderSingle_02
		{
			[CompilerGenerated]
			get
			{
				return _003CWindowSliderSingle_02_003Ek__BackingField;
			}
		}

		public static DoorDescription DoorSingleMetal_02_Basement
		{
			[CompilerGenerated]
			get
			{
				return _003CDoorSingleMetal_02_Basement_003Ek__BackingField;
			}
		}

		public static DoorDescription DoorTrailer
		{
			[CompilerGenerated]
			get
			{
				return _003CDoorTrailer_003Ek__BackingField;
			}
		}

		public static DoorDescription DoorSingleGlass_02
		{
			[CompilerGenerated]
			get
			{
				return _003CDoorSingleGlass_02_003Ek__BackingField;
			}
		}

		public static DoorDescription DraftDoorDoubleContainer
		{
			[CompilerGenerated]
			get
			{
				return _003CDraftDoorDoubleContainer_003Ek__BackingField;
			}
		}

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
}
