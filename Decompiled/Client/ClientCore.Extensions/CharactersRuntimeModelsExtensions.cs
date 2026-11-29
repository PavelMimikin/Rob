using System.Numerics;
using Models.Models.BattleCharacter;
using Models.Models.Content;
using Models.Models.LookDirection;
using Models.Models.TransformModel;

namespace ClientCore.Extensions;

public static class CharactersRuntimeModelsExtensions
{
	public static void UpdateCharacterByVehicleSeat(BattleCharacterModel battleCharacterModel, Vector3 seatWorldPosition, Quaternion seatWorldOrientation)
	{
	}

	public static void UpdateCharacterByReplicatedData(BattleCharacterModel battleCharacterModel)
	{
	}

	private static void SetPositionAndOrientation(in Vector3 position, float rx, float ry, float rz, ITransformModel transform)
	{
	}

	private static void SetLookDirection(in Vector3 value, LookDirectionModel lookDirection)
	{
	}

	public static void UpdateCharacterEmotionByReplicatedData(BattleCharacterModel battleCharacterModel, ContentCacheModel contentCacheModel)
	{
	}
}
