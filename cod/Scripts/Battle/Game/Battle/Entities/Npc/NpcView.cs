using Core;
using Game.Battle.Entities.Npc.VigilantNpc;
using Game.Battle.Entities.Player.Talks;
using Game.Battle.Laptop.ShopBuy;
using Game.Battle.Target;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Battle.Entities.Npc
{
	public class NpcView : MonoBehaviour
	{
		[SerializeField]
		private VigilantNpcView _vigilant;

		[SerializeField]
		private IdentifiedProperty<TalkDescription> _talkDescription;

		[field: SerializeField]
		public TargetObjectView TargetObjectView { get; private set; }

		[field: SerializeField]
		public Transform ColliderDefaultTransform { get; private set; }

		[field: SerializeField]
		public Transform ColliderKnockoutTransform { get; private set; }

		[field: SerializeField]
		public bool IsVigilant { get; private set; }

		[field: SerializeField]
		public bool IsTrader { get; private set; }

		[field: SerializeField]
		public Transform MarkerRoot { get; private set; }

		[field: SerializeField]
		public LocalizedString Nickname { get; private set; }

		[field: SerializeField]
		public InventoryFilterViewDescription[] Filters { get; private set; }

		[field: SerializeField]
		public bool IsUnique { get; private set; }

		[field: SerializeField]
		public NpcUniqueAnimatorView UniqueAnimatorView { get; private set; }

		[field: SerializeField]
		public Transform FootPositionTransform { get; private set; }

		[field: SerializeField]
		public TalkDialogSceneView TalkDialogSceneView { get; private set; }

		public TalkDescription Talk
		{
			get
			{
				return null;
			}
		}

		public bool TryGetVigilantView(out VigilantNpcView vigilant)
		{
			vigilant = null;
			return false;
		}
	}
}
