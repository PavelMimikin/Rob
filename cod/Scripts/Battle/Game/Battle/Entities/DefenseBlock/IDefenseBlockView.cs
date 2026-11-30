using UnityEngine;
using Utils.UiState;

namespace Game.Battle.Entities.DefenseBlock
{
	public interface IDefenseBlockView
	{
		EnumStateElement<DefenseBlockState> Status { get; }

		Vector3 MarkerPosition { get; }

		Transform ViewTransform { get; }
	}
}
