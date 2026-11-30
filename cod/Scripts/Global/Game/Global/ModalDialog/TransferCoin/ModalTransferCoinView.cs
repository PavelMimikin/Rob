using Game.Global.Clan.ClanSettings;
using UI;
using UnityEngine;

namespace Game.Global.ModalDialog.TransferCoin
{
	public class ModalTransferCoinView : MonoBehaviour
	{
		[field: SerializeField]
		public InputFieldCultureCurrencyView InputFieldCultureNumberView { get; private set; }

		[field: SerializeField]
		public InputFieldWithErrorView InputFieldWithErrorView { get; private set; }
	}
}
