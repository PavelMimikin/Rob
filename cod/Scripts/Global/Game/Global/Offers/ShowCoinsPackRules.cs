using Framework.Async.Awaiter;
using Framework.Core.Either;
using Framework.Core.Unit;
using Game.Global.ModalDialog;
using Game.Global.Payments;
using Game.Global.ProcessingDialog;
using Models.References;
using Network.Connection;
using UnityEngine.Localization;

namespace Game.Global.Offers
{
	public static class ShowCoinsPackRules
	{
		public const string CanceledByUserAwaiter = "canceled_by_user";

		public const string HasNoPack = "canceled_by_user";

		public const string Unavailable = "unavailable";

		private static readonly IEither<string, Unit> _okEither;

		private static readonly IEither<string, Unit> _canceledByUserEither;

		private static readonly IEither<string, Unit> _hasNoPackEither;

		private static readonly IEither<string, Unit> _unavailableEither;

		public static IAwaiter<IEither<string, Unit>> BuyCoinsNotEnough(int needCryptoCoins, ICoinsReadonlyModel cryptoCoinsModel, ICoinsReadonlyModel coinsModel, ModalDialogModel modalDialogModel, IRoomConnection roomConnection, IPaymentsProcessor paymentsProcessor, PaymentsModel paymentsModel, CryptoCoinsPackViewDescriptions viewDescriptions, ProcessingScreenModel processingScreenModel, LocalizedString processingDescription, InputActions.BattleActions inputActions)
		{
			return null;
		}

		public static void ShowSteamOverlayRequirement(ModalDialogModel modalDialogModel, CryptoCoinsPackViewDescriptions viewDescriptions, InputActions.BattleActions inputActions)
		{
		}

		private static bool TryGetCoinsPack(int needCoins, out CryptoCoinsPackDescription result)
		{
			result = null;
			return false;
		}
	}
}
