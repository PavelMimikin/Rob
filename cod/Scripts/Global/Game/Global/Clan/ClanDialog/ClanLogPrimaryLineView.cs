using UnityEngine;
using Utils.UiState;

namespace Game.Global.Clan.ClanDialog
{
	public class ClanLogPrimaryLineView : ClanLogLineView
	{
		public enum ClanLogPrimaryLineType
		{
			Won = 0,
			Lost = 1
		}

		public enum ClanLogPrimaryLineImageType
		{
			ConquestObject = 0,
			ConquestSector = 1
		}

		[field: SerializeField]
		public EnumStateElement<ClanLogPrimaryLineType> WinState { get; private set; }

		[field: SerializeField]
		public EnumStateElement<ClanLogPrimaryLineImageType> ImageState { get; private set; }
	}
}
