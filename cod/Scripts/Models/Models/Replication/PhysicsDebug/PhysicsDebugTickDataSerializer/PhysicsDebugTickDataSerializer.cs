using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Framework.Core.BinaryStream;
using Models.Models.PhysicsDebug.Data;
using Models.Models.PhysicsDebug.Data.BattleCharacter;
using Models.Models.PhysicsDebug.Data.Car;
using Models.Models.PhysicsDebug.Data.Helicopter;
using Models.Models.PhysicsDebug.Data.KinematicObject;
using Models.Physics.Utils;

namespace Models.Replication.PhysicsDebug.PhysicsDebugTickDataSerializer
{
	public class PhysicsDebugTickDataSerializer : IPhysicsDebugTickDataSerializer
	{
		public void Encode(IBinaryWriteStream stream, PhysicsDebugTickData data)
		{
		}

		public bool TryDecode(IBinaryReadStream stream, out PhysicsDebugTickData data)
		{
			data = null;
			return false;
		}

		private void EncodeCarsTickData(IBinaryWriteStream stream, Dictionary<int, PhysicsDebugCarTickData> cars)
		{
		}

		private bool TryDecodeCarsTickData(IBinaryReadStream stream, Dictionary<int, PhysicsDebugCarTickData> cars)
		{
			return false;
		}

		private void EncodeCarTickData(IBinaryWriteStream stream, PhysicsDebugCarTickData data)
		{
		}

		private bool TryDecodeCarTickData(IBinaryReadStream stream, PhysicsDebugCarTickData data)
		{
			return false;
		}

		private void EncodeCarWheelsTickData(IBinaryWriteStream stream, PhysicsDebugCarWheelTickData[] data)
		{
		}

		private bool TryDecodeCarWheelsTickData(IBinaryReadStream stream, PhysicsDebugCarWheelTickData[] data)
		{
			return false;
		}

		private void EncodeCarWheelTickData(IBinaryWriteStream stream, PhysicsDebugCarWheelTickData data)
		{
		}

		private bool TryDecodeCarWheelTickData(IBinaryReadStream stream, PhysicsDebugCarWheelTickData data)
		{
			return false;
		}

		private void EncodeCarSubTicksData(IBinaryWriteStream stream, PhysicsDebugCarSubTickData[] data)
		{
		}

		private bool TryDecodeCarSubTicksData(IBinaryReadStream stream, PhysicsDebugCarSubTickData[] data)
		{
			return false;
		}

		private void EncodeCarSubTickData(IBinaryWriteStream stream, PhysicsDebugCarSubTickData data)
		{
		}

		private bool TryDecodeCarSubTickData(IBinaryReadStream stream, PhysicsDebugCarSubTickData data)
		{
			return false;
		}

		private void EncodeManifolds(IBinaryWriteStream stream, ManifoldPoint[] manifolds, int manifoldsCount)
		{
		}

		private bool TryDecodeManifolds(IBinaryReadStream stream, ref ManifoldPoint[] manifolds, out int manifoldsCount)
		{
			manifoldsCount = default(int);
			return false;
		}

		private void EncodeManifold(IBinaryWriteStream stream, [In][IsReadOnly] ref ManifoldPoint manifold)
		{
		}

		private bool TryDecodeManifold(IBinaryReadStream stream, ref ManifoldPoint manifold)
		{
			return false;
		}

		private void EncodeHelicoptersTickData(IBinaryWriteStream stream, Dictionary<int, PhysicsDebugHelicopterTickData> helicopters)
		{
		}

		private bool TryDecodeHelicoptersTickData(IBinaryReadStream stream, Dictionary<int, PhysicsDebugHelicopterTickData> helicopters)
		{
			return false;
		}

		private void EncodeHelicopterTickData(IBinaryWriteStream stream, PhysicsDebugHelicopterTickData data)
		{
		}

		private bool TryDecodeHelicopterTickData(IBinaryReadStream stream, PhysicsDebugHelicopterTickData data)
		{
			return false;
		}

		private void EncodeHelicopterWheelsTickData(IBinaryWriteStream stream, PhysicsDebugHelicopterWheelTickData[] data)
		{
		}

		private bool TryDecodeHelicopterWheelsTickData(IBinaryReadStream stream, PhysicsDebugHelicopterWheelTickData[] data)
		{
			return false;
		}

		private void EncodeHelicopterWheelTickData(IBinaryWriteStream stream, PhysicsDebugHelicopterWheelTickData data)
		{
		}

		private bool TryDecodeHelicopterWheelTickData(IBinaryReadStream stream, PhysicsDebugHelicopterWheelTickData data)
		{
			return false;
		}

		private void EncodeHelicopterSubTicksData(IBinaryWriteStream stream, PhysicsDebugHelicopterSubTickData[] data)
		{
		}

		private bool TryDecodeHelicopterSubTicksData(IBinaryReadStream stream, PhysicsDebugHelicopterSubTickData[] data)
		{
			return false;
		}

		private void EncodeHelicopterSubTickData(IBinaryWriteStream stream, PhysicsDebugHelicopterSubTickData data)
		{
		}

		private bool TryDecodeHelicopterSubTickData(IBinaryReadStream stream, PhysicsDebugHelicopterSubTickData data)
		{
			return false;
		}

		private void EncodeBattleCharactersTickData(IBinaryWriteStream stream, Dictionary<int, PhysicsDebugBattleCharacterTickData> battleCharacters)
		{
		}

		private bool TryDecodeBattleCharactersTickData(IBinaryReadStream stream, Dictionary<int, PhysicsDebugBattleCharacterTickData> battleCharacters)
		{
			return false;
		}

		private void EncodeBattleCharacterTickData(IBinaryWriteStream stream, PhysicsDebugBattleCharacterTickData data)
		{
		}

		private bool TryDecodeBattleCharacterTickData(IBinaryReadStream stream, PhysicsDebugBattleCharacterTickData data)
		{
			return false;
		}

		private void EncodeBattleCharacterSubTicksData(IBinaryWriteStream stream, PhysicsDebugBattleCharacterSubTickData[] data)
		{
		}

		private bool TryDecodeBattleCharacterSubTicksData(IBinaryReadStream stream, PhysicsDebugBattleCharacterSubTickData[] data)
		{
			return false;
		}

		private void EncodeBattleCharacterSubTickData(IBinaryWriteStream stream, PhysicsDebugBattleCharacterSubTickData data)
		{
		}

		private bool TryDecodeBattleCharacterSubTickData(IBinaryReadStream stream, PhysicsDebugBattleCharacterSubTickData data)
		{
			return false;
		}

		private void EncodeKinematicObjectsControllersTickData(IBinaryWriteStream stream, Dictionary<int, PhysicsDebugKinematicObjectsControllerTickData> kinematicObjectsControllers)
		{
		}

		private bool TryDecodeKinematicObjectsControllersTickData(IBinaryReadStream stream, Dictionary<int, PhysicsDebugKinematicObjectsControllerTickData> kinematicObjects)
		{
			return false;
		}

		private void EncodeKinematicObjectsControllerTickData(IBinaryWriteStream stream, PhysicsDebugKinematicObjectsControllerTickData data)
		{
		}

		private bool TryDecodeKinematicObjectsControllerTickData(IBinaryReadStream stream, PhysicsDebugKinematicObjectsControllerTickData data)
		{
			return false;
		}

		private void EncodeKinematicObjectsControllerSubTicksData(IBinaryWriteStream stream, PhysicsDebugKinematicObjectsControllerSubTickData[] data)
		{
		}

		private bool TryDecodeKinematicObjectsControllerSubTicksData(IBinaryReadStream stream, PhysicsDebugKinematicObjectsControllerSubTickData[] data)
		{
			return false;
		}

		private void EncodeKinematicObjectsControllerSubTickData(IBinaryWriteStream stream, PhysicsDebugKinematicObjectsControllerSubTickData data)
		{
		}

		private bool TryDecodeKinematicObjectsControllerSubTickData(IBinaryReadStream stream, PhysicsDebugKinematicObjectsControllerSubTickData data)
		{
			return false;
		}

		private void EncodeKinematicObjectSubTickData(IBinaryWriteStream stream, PhysicsDebugKinematicObjectSubTickData data)
		{
		}

		private bool TryDecodeKinematicObjectSubTickData(IBinaryReadStream stream, PhysicsDebugKinematicObjectSubTickData data)
		{
			return false;
		}

		private void EncodePhysicsDebugBattleCharacterGroundAndWaterCheckBySphereCastTickData(IBinaryWriteStream stream, PhysicsDebugBattleCharacterGroundAndWaterCheckBySphereCastTickData data)
		{
		}

		private bool TryDecodePhysicsDebugBattleCharacterGroundAndWaterCheckBySphereCastTickData(IBinaryReadStream stream, PhysicsDebugBattleCharacterGroundAndWaterCheckBySphereCastTickData data)
		{
			return false;
		}

		private void EncodePhysicsDebugBattleCharacterWaterTickData(IBinaryWriteStream stream, PhysicsDebugBattleCharacterWaterTickData data)
		{
		}

		private bool TryDecodePhysicsDebugBattleCharacterWaterTickData(IBinaryReadStream stream, PhysicsDebugBattleCharacterWaterTickData data)
		{
			return false;
		}

		private void EncodePhysicsDebugBattleCharacterHeightAboveWaterTickData(IBinaryWriteStream stream, PhysicsDebugBattleCharacterHeightAboveWaterTickData data)
		{
		}

		private bool TryDecodePhysicsDebugBattleCharacterHeightAboveWaterTickData(IBinaryReadStream stream, PhysicsDebugBattleCharacterHeightAboveWaterTickData data)
		{
			return false;
		}

		private void EncodePhysicsDebugBattleCharacterWaterCheckByCollisionsTickData(IBinaryWriteStream stream, PhysicsDebugBattleCharacterWaterCheckByCollisionsTickData data)
		{
		}

		private bool TryDecodePhysicsDebugBattleCharacterWaterCheckByCollisionsTickData(IBinaryReadStream stream, PhysicsDebugBattleCharacterWaterCheckByCollisionsTickData data)
		{
			return false;
		}

		private void EncodePhysicsDebugCharacterControllerInputVelocitySystemTickData(IBinaryWriteStream stream, PhysicsDebugCharacterControllerInputVelocitySystemTickData data)
		{
		}

		private bool TryDecodePhysicsDebugCharacterControllerInputVelocitySystemTickData(IBinaryReadStream stream, PhysicsDebugCharacterControllerInputVelocitySystemTickData data)
		{
			return false;
		}
	}
}
