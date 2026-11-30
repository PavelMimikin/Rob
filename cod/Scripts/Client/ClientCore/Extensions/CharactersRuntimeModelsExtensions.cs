using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.Models.BattleCharacter;
using Models.Models.Content;
using Models.Models.LookDirection;
using Models.Models.TransformModel;

namespace ClientCore.Extensions
{
	public static class CharactersRuntimeModelsExtensions
	{
		public static void UpdateCharacterByVehicleSeat(BattleCharacterModel battleCharacterModel, Vector3 seatWorldPosition, Quaternion seatWorldOrientation)
		{
		}

		public static void UpdateCharacterByReplicatedData(BattleCharacterModel battleCharacterModel)
		{
		}

		private static void SetPositionAndOrientation([In][IsReadOnly] ref Vector3 position, float rx, float ry, float rz, ITransformModel transform)
		{
		}

		private static void SetLookDirection([In][IsReadOnly] ref Vector3 value, LookDirectionModel lookDirection)
		{
		}

		public static void UpdateCharacterEmotionByReplicatedData(BattleCharacterModel battleCharacterModel, ContentCacheModel contentCacheModel)
		{
		}
	}
}
