using Content.ContentWrappers;
using UnityEngine;

namespace Game.Battle.EntityModel.BattleCharacter.Views
{
	public class HandcuffView : MonoBehaviour, IComponentContent
	{
		[field: SerializeField]
		public RendersVisibleView RendersVisibleView { get; private set; }

		public void ResetOnDisposeContent()
		{
		}
	}
}
