using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.DamageZone;

namespace Models.References.KinematicObject
{
	public static class KinematicObjectsControllerEntityDescriptionBinarySerializer
	{
		public static void WriteKinematicObjectsControllerEntityDescription(this IBinaryWriteStream stream0, KinematicObjectsControllerEntityDescription value)
		{
		}

		public static bool TryReadKinematicObjectsControllerEntityDescription(this IBinaryReadStream stream0, ReadOnlyEnum<DamageZoneEffectDescription> DamageZoneEffectDescriptionEnum, ReadOnlyEnum<KinematicObjectMovementStateDescription> KinematicObjectMovementStateDescriptionEnum, out KinematicObjectsControllerEntityDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
