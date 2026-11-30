using Content.ContentWrappers;
using Game.Global;
using UnityEngine;
using Utils.TweenAnimation;

namespace Game.Battle.EntityModel.BattleCharacter.Equipment
{
	public class CharacterUsableItemView : MonoBehaviour, IComponentContent
	{
		[field: SerializeField]
		public RendersVisibleView RendersVisibleView { get; private set; }

		[field: SerializeField]
		public TweenAnimation TweenAnimation { get; private set; }

		[field: SerializeField]
		public MaterialInstanceWrapper MaterialInstanceWrapper { get; private set; }

		public void ResetOnDisposeContent()
		{
		}
	}
}
