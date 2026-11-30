using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References;
using Models.References.Character;
using Models.References.Character.Customizer;
using Models.References.Damage;
using Models.References.Door;
using Models.References.KinematicObject;
using Models.References.Location;
using Models.References.Vehicle.Seat;
using Models.References.Water.Plot;

namespace Models.Models
{
	public static class ReferencesBinarySerializer
	{
		public static void WriteReferences(this IBinaryWriteStream stream0, References value)
		{
		}

		public static bool TryReadReferences(this IBinaryReadStream stream0, ReadOnlyEnum<BattleCharacterAnimatorLayerDescription> BattleCharacterAnimatorLayerDescriptionEnum, ReadOnlyEnum<BattleCharacterAnimatorMaskDescription> BattleCharacterAnimatorMaskDescriptionEnum, ReadOnlyEnum<BattleCharacterAnimatorStateDescription> BattleCharacterAnimatorStateDescriptionEnum, ReadOnlyEnum<CharacterSexDescription> CharacterSexDescriptionEnum, ReadOnlyEnum<CompoundWallDoorSlotDescription> CompoundWallDoorSlotDescriptionEnum, ReadOnlyEnum<DamageTypeDescription> DamageTypeDescriptionEnum, ReadOnlyEnum<KinematicObjectMovementStateDescription> KinematicObjectMovementStateDescriptionEnum, ReadOnlyEnum<LocationDescription> LocationDescriptionEnum, ReadOnlyEnum<OutbuildingDoorSlotDescription> OutbuildingDoorSlotDescriptionEnum, ReadOnlyEnum<OutbuildingPlotWaterZoneSlotDescription> OutbuildingPlotWaterZoneSlotDescriptionEnum, ReadOnlyEnum<PlotHelicopterSlotDescription> PlotHelicopterSlotDescriptionEnum, ReadOnlyEnum<SettlementDescription> SettlementDescriptionEnum, ReadOnlyEnum<TutorialStepDescription> TutorialStepDescriptionEnum, ReadOnlyEnum<UserTargetBattleDescription> UserTargetBattleDescriptionEnum, ReadOnlyEnum<VehicleSeatSlotDescription> VehicleSeatSlotDescriptionEnum, ReadOnlyEnum<VehicleSeatTypeDescription> VehicleSeatTypeDescriptionEnum, out References value0)
		{
			value0 = null;
			return false;
		}
	}
}
