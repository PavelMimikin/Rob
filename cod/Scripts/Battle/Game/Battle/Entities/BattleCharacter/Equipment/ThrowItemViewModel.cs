using Content.Disposable;
using Game.Battle.EntityModel.BattleCharacter.Equipment;
using Models.References.Inventory;

namespace Game.Battle.Entities.BattleCharacter.Equipment
{
	public class ThrowItemViewModel
	{
		public IDisposableContent<CharacterUsableItemView> ViewContent { get; private set; }

		public ThrowableItemDescription ThrowableItem { get; private set; }

		public bool HasView
		{
			get
			{
				return false;
			}
		}

		public void Set(IDisposableContent<CharacterUsableItemView> viewContent, ThrowableItemDescription throwableItem)
		{
		}

		public void Clear()
		{
		}
	}
}
