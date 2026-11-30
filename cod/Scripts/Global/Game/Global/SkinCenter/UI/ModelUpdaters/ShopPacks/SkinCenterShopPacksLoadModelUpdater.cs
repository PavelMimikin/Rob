using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Core.Updater;
using Framework.Core.Now;
using Framework.Value.Values;
using Game.Global.Localization;
using Game.Global.SkinCenter.UI.Models;
using Game.Shared.Models;
using GameStates;
using Models.Models.ShopPacks;
using Models.References.ShopPack;
using Network.Connection;

namespace Game.Global.SkinCenter.UI.ModelUpdaters.ShopPacks
{
	public class SkinCenterShopPacksLoadModelUpdater : IUpdater
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CLoadShopPacks_003Ed__10 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public SkinCenterShopPacksLoadModelUpdater _003C_003E4__this;

			private object _003C_003Eu__1;

			private void MoveNext()
			{
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private readonly IRoomConnection _roomConnection;

		private readonly RoomConnectionInfo _connectionInfo;

		private readonly PersonalNotificationModel _personalNotificationModel;

		private readonly GlobalLocalizationKeys _globalLocalization;

		private readonly SkinCenterShopPacksModel _skinCenterShopPacksModel;

		private readonly ShopPackOwnershipModel _shopPackOwnership;

		private readonly INow _now;

		private bool _inProcess;

		public SkinCenterShopPacksLoadModelUpdater(IRoomConnection roomConnection, RoomConnectionInfo connectionInfo, PersonalNotificationModel personalNotificationModel, GlobalLocalizationKeys globalLocalization, SkinCenterShopPacksModel skinCenterShopPacksModel, ShopPackOwnershipModel shopPackOwnership, INow now)
		{
		}

		public void Update()
		{
		}

		[AsyncStateMachine(typeof(_003CLoadShopPacks_003Ed__10))]
		private void LoadShopPacks()
		{
		}

		private bool TryParseShopPacks(IValue response)
		{
			return false;
		}

		private void AddRegularPacks(List<ShopPackDescription> setPacks, List<ShopPackDescription> featuredPacks, long now, bool isPurchased)
		{
		}

		private void AddFeaturedPacksInRotationOrder(List<ShopPackDescription> featuredPacks, long now)
		{
		}

		private static bool IsDisplayed(ShopPackDescription description, long now)
		{
			return false;
		}

		private static bool TryParseCurrentFeaturedOffer(IReadOnlyList<IValue> offer, out ShopPackDescription pack, out int cryptoCoinsPrice)
		{
			pack = null;
			cryptoCoinsPrice = default(int);
			return false;
		}

		private static List<ShopPackDescription> ParsePacks(IReadOnlyList<IValue> ids)
		{
			return null;
		}

		private ShopPackDescription GetDefaultSelectedPack()
		{
			return null;
		}
	}
}
