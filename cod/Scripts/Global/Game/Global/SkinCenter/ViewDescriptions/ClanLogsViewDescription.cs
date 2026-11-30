using Content.ContentWrappers;
using Game.Global.Clan.ClanDialog;
using Game.Global.UI;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Game.Global.SkinCenter.ViewDescriptions
{
	[CreateAssetMenu(fileName = "ClanLogsViewDescription", menuName = "ScriptableObjects/ViewDescription/Clan/ClanLogsViewDescription")]
	public class ClanLogsViewDescription : ScriptableObject, ISerializationCallbackReceiver
	{
		[SerializeField]
		private AssetReference _clanAddCashEventView;

		[SerializeField]
		private AssetReference _clanPrimaryEventView;

		[SerializeField]
		private AssetReference _clanSimpleEventView;

		[SerializeField]
		private AssetReference _clanCashEventView;

		[SerializeField]
		private AssetReference _clanDate;

		public PooledLoadedComponentContent<ClanLogAddedCashLineView> ClanAddCashEventView { get; private set; }

		public PooledLoadedComponentContent<ClanLogPrimaryLineView> ClanPrimaryEventView { get; private set; }

		public PooledLoadedComponentContent<ClanLogSimpleLineView> ClanSimpleEventView { get; private set; }

		public PooledLoadedComponentContent<ClanLogCashLineView> ClanCashEventView { get; private set; }

		public PooledLoadedComponentContent<LogDateView> ClanDate { get; private set; }

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
		}
	}
}
