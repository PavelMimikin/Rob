using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.Models.BattleCharacterStateModel;
using Models.Models.CharacterReplicatedTransform;
using Models.Models.TransformModel;

namespace Models.Utils.Extensions
{
	public static class CharacterTransformExtensions
	{
		public static void SetPosition([In][IsReadOnly] ref Vector3 position, ITransformModel transformModel, CharacterReplicatedTransformModel replicatedTransformModel, IBattleCharacterStateModel stateModel)
		{
		}

		public static void SetRotation(float yaw, float pitch, float roll, ITransformModel transformModel, CharacterReplicatedTransformModel replicatedTransformModel, IBattleCharacterStateModel stateModel)
		{
		}

		public static void SetYaw(float value, ITransformModel transformModel, CharacterReplicatedTransformModel replicatedTransformModel, IBattleCharacterStateModel stateModel)
		{
		}

		public static void SetPitch(float value, ITransformModel transformModel, CharacterReplicatedTransformModel replicatedTransformModel, IBattleCharacterStateModel stateModel)
		{
		}

		public static void SetRoll(float value, ITransformModel transformModel, CharacterReplicatedTransformModel replicatedTransformModel, IBattleCharacterStateModel stateModel)
		{
		}

		private static void UpdateRotation(ITransformModel transformModel, CharacterReplicatedTransformModel replicatedTransformModel)
		{
		}

		private static bool IsCharacterNotInVehicle(IBattleCharacterStateModel stateModel)
		{
			return false;
		}
	}
}
