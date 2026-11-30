using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Framework.Replication.Data.List;
using Framework.Replication.Data.Primitive;
using Framework.Value.Values;
using Models.References;
using Models.References.Builder;
using Models.References.Car;
using Models.References.GlobalProgression;
using Models.References.Helicopter;
using Models.References.Location;
using Models.References.Realm;
using UnityEngine;

namespace Game.Global.PlayerPrefsFile
{
	public class PlayerPrefsModel : SerializedModel<PlayerPrefsData>
	{
		[CompilerGenerated]
		private readonly UnlockedSkinsPrefsModel _003CUnlockedSkinsPrefsModel_003Ek__BackingField;

		public string DebugName
		{
			get
			{
				return null;
			}
		}

		public bool NeedShowClanBattleEnter
		{
			get
			{
				return false;
			}
		}

		public long ClanRequestsClickTs
		{
			get
			{
				return 0L;
			}
			set
			{
			}
		}

		public string LastClanTag
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public bool IsNeedShowEarlyBuildMenuPopup
		{
			get
			{
				return false;
			}
		}

		public ListData<RevealContainerPrefsData> RevealContainers
		{
			get
			{
				return null;
			}
		}

		public bool CanShowConfiscationPopup
		{
			get
			{
				return false;
			}
		}

		public long LastShowConfiscationPopupTime
		{
			get
			{
				return 0L;
			}
			set
			{
			}
		}

		public long LastShowConfiscationNotificationTime
		{
			get
			{
				return 0L;
			}
			set
			{
			}
		}

		public int ConfiscationLastRealmId
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public bool IsObjectivesPanelVisible
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public long ClanAppointmentClickTs
		{
			get
			{
				return 0L;
			}
			set
			{
			}
		}

		public long ClanProtectionClickTs
		{
			get
			{
				return 0L;
			}
			set
			{
			}
		}

		public IEnumerable<string> VendorNewlyUnlockedItems
		{
			get
			{
				return null;
			}
		}

		public int VendorTreeNotifiedImprisonmentYears
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public bool HasVendorTreeNewNodes
		{
			get
			{
				return false;
			}
		}

		public TaxCollectionPrefsData TaxCollectionPrefsData
		{
			get
			{
				return null;
			}
		}

		public UnlockedSkinsPrefsModel UnlockedSkinsPrefsModel
		{
			[CompilerGenerated]
			get
			{
				return _003CUnlockedSkinsPrefsModel_003Ek__BackingField;
			}
		}

		public bool InitialResetCheckWasPerformed { private get; set; }

		public PlayerPrefsModel()
			: base((Func<PlayerPrefsData>)null)
		{
		}

		public bool Deserialize(IValue value)
		{
			return false;
		}

		public IValue Serialize()
		{
			return null;
		}

		public bool HasRealm(int realmId)
		{
			return false;
		}

		public void SetRealm(int realmId)
		{
		}

		public void ClearPerRealmPrefs()
		{
		}

		public void SetSkipShowClanBattleEnter(bool skip)
		{
		}

		public void SetEarlyBuildMenuPopupShown()
		{
		}

		public bool IsConfirmationAccepted(PlayerPrefsConfirmationFlag flag)
		{
			return false;
		}

		public void AcceptConfirmation(PlayerPrefsConfirmationFlag flag)
		{
		}

		public void SetSkipConfiscationPopup(bool skip)
		{
		}

		public void SetLastRealmResidenceTime(long time)
		{
		}

		public float GetLastRealmCameraDistance(float defaultDistance)
		{
			return 0f;
		}

		public Vector3 GetLastRealmCameraPosition(Vector3 defaultPosition)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector3);
		}

		public void SetLastRealmCamera(float distance, Vector3 position)
		{
		}

		public bool HasSeenRealmSector(SectorDescription sectorDescription)
		{
			return false;
		}

		public bool HasSeenRealmSectorClan(SectorDescription sectorDescription, string clanId)
		{
			return false;
		}

		public void SetRealmSectorClan(SectorDescription sectorDescription, string clanId)
		{
		}

		public void RemoveRealmSector(SectorDescription sectorDescription)
		{
		}

		public bool HasSeenRealmSettlement(SectorDescription sectorDescription, SettlementDescription settlementDescription)
		{
			return false;
		}

		public void AddRealmSettlement(SectorDescription sectorDescription, SettlementDescription settlementDescription)
		{
		}

		public void RemoveRealmSettlement(SectorDescription sectorDescription, SettlementDescription settlementDescription)
		{
		}

		public bool TryMarkPresentedCar(CarSlotDescription description)
		{
			return false;
		}

		public bool TryMarkPresentedHelicopter(HelicopterSlotDescription description)
		{
			return false;
		}

		public bool TryMarkPresentedMainBuilding(MainBuildingDescription description)
		{
			return false;
		}

		public bool TryMarkPresentedOutbuilding(OutbuildingDescription description)
		{
			return false;
		}

		public bool TryMarkPresentedCompoundWall(CompoundWallDescription description)
		{
			return false;
		}

		public bool TryMarkPresentedLocations(LocationDescription description)
		{
			return false;
		}

		public bool ShouldLoadLocationPresentation(LocationDescription description)
		{
			return false;
		}

		public bool NeedPresentLocation(LocationDescription description)
		{
			return false;
		}

		public void MarkReputationItemSeen(ImprisonmentAwardItemDescription description)
		{
		}

		public bool IsNewReputationItem(ImprisonmentAwardItemDescription description)
		{
			return false;
		}

		private IPrimitiveData<bool> GetConfirmationFlag(PlayerPrefsConfirmationFlag flag)
		{
			return null;
		}

		public void AddVendorNewlyUnlockedItems(string vendorItem)
		{
		}

		public void RemoveVendorNewlyUnlockedItems(string vendorItem)
		{
		}

		public void AddVendorTreeNewNode(string nodeId)
		{
		}

		public bool IsVendorTreeNodeNew(string nodeId)
		{
			return false;
		}

		public void RemoveVendorTreeNewNode(string nodeId)
		{
		}

		public void AddAchievementStickerRevealed(string key)
		{
		}

		public bool IsAchievementStickerRevealed(string key)
		{
			return false;
		}

		public void TryResetByCreationTs(long creationTs)
		{
		}

		private static bool TryMarkPresented(IPrimitiveData<bool> presented)
		{
			return false;
		}

		private void Reset()
		{
		}
	}
}
