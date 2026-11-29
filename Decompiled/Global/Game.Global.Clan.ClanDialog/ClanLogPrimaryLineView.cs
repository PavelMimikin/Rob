using UnityEngine;
using Utils.UiState;

namespace Game.Global.Clan.ClanDialog;

public class ClanLogPrimaryLineView : ClanLogLineView
{
	public enum ClanLogPrimaryLineType
	{
		Won,
		Lost
	}

	public enum ClanLogPrimaryLineImageType
	{
		ConquestObject,
		ConquestSector
	}

	[field: SerializeField]
	public EnumStateElement<ClanLogPrimaryLineType> WinState { get; private set; }

	[field: SerializeField]
	public EnumStateElement<ClanLogPrimaryLineImageType> ImageState { get; private set; }
}
