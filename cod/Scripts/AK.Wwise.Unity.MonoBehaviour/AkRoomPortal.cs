using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

[AddComponentMenu("Wwise/Spatial Audio/AkRoomPortal")]
[RequireComponent(typeof(BoxCollider))]
[DisallowMultipleComponent]
public class AkRoomPortal : AkTriggerHandler
{
	[IsReadOnly]
	private struct PortalValidationCheck
	{
		public readonly bool Passed;

		public readonly string ErrorMessage;

		public readonly Object Context;

		private PortalValidationCheck(bool passed, string errorMessage, Object context)
		{
			Passed = false;
			ErrorMessage = null;
			Context = null;
		}

		public static PortalValidationCheck Pass()
		{
			return default(PortalValidationCheck);
		}

		public static PortalValidationCheck Fail(string errorMessage, Object context)
		{
			return default(PortalValidationCheck);
		}
	}

	public enum State
	{
		Closed = 0,
		Open = 1
	}

	private static readonly Color _portalColor;

	private static readonly Color _portalCenterLineColor;

	private static readonly Collider[] _overlapResults;

	public const int MAX_ROOMS_PER_PORTAL = 2;

	public State initialState;

	private bool active;

	public List<int> closePortalTriggerList;

	[SerializeField]
	private AkRoom[] rooms;

	[Tooltip("Set to true to set this portal as static: a portal that will not move during gameplay. A non-static portal will check the state of its transform each frame and update the portal in Wwise if there is a change.")]
	public bool isStatic;

	private AkRoom.PriorityList[] roomList;

	private AkTransform portalTransform;

	private AkExtent portalExtent;

	private string portalName;

	public BoxCollider portalCollider;

	private bool portalSet;

	private bool portalNeedsUpdate;

	private bool sidePositionsCached;

	private readonly Vector3[] sidePositions;

	private ulong[] previousRoomIDs;

	public bool portalActive
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	private ulong frontRoomID
	{
		get
		{
			return 0uL;
		}
	}

	private ulong backRoomID
	{
		get
		{
			return 0uL;
		}
	}

	public AkRoom frontRoom
	{
		get
		{
			return null;
		}
	}

	public AkRoom backRoom
	{
		get
		{
			return null;
		}
	}

	public bool IsValid
	{
		get
		{
			return false;
		}
	}

	public bool ValidateWithError()
	{
		return false;
	}

	private bool ReportIfInvalid(PortalValidationCheck check)
	{
		return false;
	}

	private PortalValidationCheck CheckRoomsAreDifferent()
	{
		return default(PortalValidationCheck);
	}

	private PortalValidationCheck CheckReverbZoneParentRelationship(AkRoom reverbZoneCandidateRoom, ulong otherRoomID, string reverbZoneCandidateLabel)
	{
		return default(PortalValidationCheck);
	}

	public AkRoom GetRoom(int index)
	{
		return null;
	}

	public bool isSetInWwise()
	{
		return false;
	}

	private void SetRoomPortal()
	{
	}

	public void UpdateRoomPortal()
	{
	}

	public bool Overlaps(AkRoom room)
	{
		return false;
	}

	public ulong GetID()
	{
		return 0uL;
	}

	protected override void Awake()
	{
	}

	protected override void Start()
	{
	}

	public override void HandleEvent(GameObject in_gameObject)
	{
	}

	public void ClosePortal(GameObject in_gameObject)
	{
	}

	protected override void OnDestroy()
	{
	}

	public override void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	public void ResetRooms()
	{
	}

	private void Update()
	{
	}

	private bool IsRoomActive(AkRoom in_room)
	{
		return false;
	}

	public void Open()
	{
	}

	public void Close()
	{
	}

	public void FindOverlappingRooms()
	{
	}

	private Vector3 GetSidePosition(int index)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default(Vector3);
	}

	private Vector3 CalculateSidePosition(int index)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default(Vector3);
	}

	private void FillRoomList(Vector3 position, AkRoom.PriorityList list)
	{
	}

	public bool UpdateRooms()
	{
		return false;
	}

	[Obsolete("This functionality is deprecated as of Wwise v2019.2.0 and will be removed in a future release.")]
	public void SetRoom(int in_roomIndex, AkRoom in_room)
	{
	}

	[Obsolete("This functionality is deprecated as of Wwise v2019.2.0 and will be removed in a future release.")]
	public void SetFrontRoom(AkRoom room)
	{
	}

	[Obsolete("This functionality is deprecated as of Wwise v2019.2.0 and will be removed in a future release.")]
	public void SetBackRoom(AkRoom room)
	{
	}

	[Obsolete("This functionality is deprecated as of Wwise v2019.2.0 and will be removed in a future release.")]
	public void UpdateSoundEngineRoomIDs()
	{
	}

	[Obsolete("This functionality is deprecated as of Wwise v2019.2.0 and will be removed in a future release.")]
	public void UpdateOverlappingRooms()
	{
	}
}
