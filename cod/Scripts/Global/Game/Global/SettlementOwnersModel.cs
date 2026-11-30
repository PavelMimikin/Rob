using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Game.Global.Models;
using Models.References;
using Models.References.Realm;

namespace Game.Global
{
	public class SettlementOwnersModel
	{
		private readonly RegionUserModel _regionUserModel;

		public Dictionary<int, global::Models.Data.OwnedSettlementData>.ValueCollection PlayerOwnedSettlements
		{
			get
			{
				return null;
			}
		}

		public int PlayerOwnedSettlementsAmount
		{
			get
			{
				return 0;
			}
		}

		public bool CanBuySettlement
		{
			get
			{
				return false;
			}
		}

		public SettlementOwnersModel(RegionUserModel regionUserModel)
		{
		}

		public bool ContainsPlayerOwnedSettlements([TupleElementNames(new string[] { "sector", "settlement" })] ValueTuple<SectorDescription, SettlementDescription> item)
		{
			return false;
		}
	}
}
