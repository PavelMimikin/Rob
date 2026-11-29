using System.Runtime.CompilerServices;
using Game.Battle.Entities.BattleCharacter.Stats;
using Game.Battle.EntityModel.BattleCharacter.Stats;
using Game.Global.UserColor;
using Models.Models.BattleCharacterSlots;
using UnityEngine;

namespace Game.Battle;

public class CharacterOverlayModel
{
	private readonly BattleCharacterSlotModel _slotModel;

	public UserColorType UserType { get; set; }

	public CharacterStatus Status { get; set; }

	public long StatusEndTs { get; set; }

	public long StatusDuration { get; set; }

	public int BribeAmount { get; set; }

	public long PublicId => 0L;

	public string Nickname => null;

	public string ClanTag => null;

	public Vector3 Position
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public bool InScreen { get; set; }

	public Vector2 AnchoredPosition
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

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
