using System;
using System.Runtime.CompilerServices;
using AK.Wwise;
using Content.ContentWrappers;
using Core;
using Framework.Core.Identified;
using Game.Battle.EntityModel.BattleCharacter.Equipment;
using IK;
using Models.References.Inventory;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Game.Battle.Equipment.UsableItem;

[Serializable]
public class UsableItemViewDescription : IIdentified, ISerializationCallbackReceiver
{
	[SerializeField]
	private AssetReference _usableItem3p;

	[field: SerializeField]
	public IdentifiedProperty<UsableItemDescription> Identified { get; private set; }

	public string Id => null;

	[field: SerializeField]
	public Switch ItemTypeSwitch { get; private set; }

	[field: SerializeField]
	public PoseIK FingerAndItemPoseMan { get; private set; }

	[field: SerializeField]
	public PoseIK FingerAndItemPoseWoman { get; private set; }

	[field: SerializeField]
	public bool CharacterSetsPoseCloseToGroundOnUse { get; private set; }

	[field: SerializeField]
	public Vector3 DroppedItemPositionRootSpace
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		private set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	[field: SerializeField]
	public Vector3 DroppedItemRotationRootSpace
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		private set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	[field: SerializeField]
	public bool HasAfakSupplies { get; private set; }

	public LoadedComponentContent<CharacterUsableItemView> UsableItem3P { get; private set; }

	void ISerializationCallbackReceiver.OnBeforeSerialize()
	{
	}

	void ISerializationCallbackReceiver.OnAfterDeserialize()
	{
	}
}
