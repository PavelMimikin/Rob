using Game.Battle.Entities.BattleCharacter.Stats;
using Game.Battle.EntityModel.BattleCharacter.Stats;
using Game.Global.UserColor;
using Models.Models.BattleCharacterSlots;
using UnityEngine;

namespace Game.Battle
{
	public class CharacterOverlayModel
	{
		private readonly BattleCharacterSlotModel _slotModel;

		public UserColorType UserType { get; set; }

		public CharacterStatus Status { get; set; }

		public long StatusEndTs { get; set; }

		public long StatusDuration { get; set; }

		public int BribeAmount { get; set; }

		public long PublicId
		{
			get
			{
				return 0L;
			}
		}

		public string Nickname
		{
			get
			{
				return null;
			}
		}

		public string ClanTag
		{
			get
			{
				return null;
			}
		}

		public Vector3 Position { get; set; }

		public bool InScreen { get; set; }

		public Vector2 AnchoredPosition { get; set; }

		public CharacterOverlayStatView.VisibleState VisibleState { get; set; }

		public bool IsVisible { get; set; }

		public bool IsNicknameVisible { get; set; }

		public bool IsIndicatorVisible { get; set; }

		public bool IsVoiceIndicatorVisible { get; set; }

		public bool IsStatusVisible { get; set; }

		public float NicknameContainerAlpha { get; set; }

		public bool IsInNicknameDistance { get; set; }

		public bool IsInClanMemberIndicatorDistance { get; set; }

		public CharacterOverlayModel(BattleCharacterSlotModel slotModel)
		{
		}
	}
}
