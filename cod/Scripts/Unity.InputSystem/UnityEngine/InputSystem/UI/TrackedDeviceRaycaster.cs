using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.Utilities;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace UnityEngine.InputSystem.UI
{
	[AddComponentMenu("Event/Tracked Device Raycaster")]
	[RequireComponent(typeof(Canvas))]
	[HelpURL("https://docs.unity3d.com/Packages/com.unity.inputsystem@1.19/manual/TrackedInputDevices.html#tracked-device-raycaster")]
	public class TrackedDeviceRaycaster : BaseRaycaster
	{
		private struct RaycastHitData
		{
			[CompilerGenerated]
			private readonly Graphic _003Cgraphic_003Ek__BackingField;

			[CompilerGenerated]
			private readonly Vector3 _003CworldHitPosition_003Ek__BackingField;

			[CompilerGenerated]
			private readonly Vector2 _003CscreenPosition_003Ek__BackingField;

			[CompilerGenerated]
			private readonly float _003Cdistance_003Ek__BackingField;

			public Graphic graphic
			{
				[IsReadOnly]
				[CompilerGenerated]
				get
				{
					return _003Cgraphic_003Ek__BackingField;
				}
			}

			public Vector3 worldHitPosition
			{
				[IsReadOnly]
				[CompilerGenerated]
				get
				{
					//IL_0001: Unknown result type (might be due to invalid IL or missing references)
					return _003CworldHitPosition_003Ek__BackingField;
				}
			}

			public Vector2 screenPosition
			{
				[IsReadOnly]
				[CompilerGenerated]
				get
				{
					//IL_0001: Unknown result type (might be due to invalid IL or missing references)
					return _003CscreenPosition_003Ek__BackingField;
				}
			}

			public float distance
			{
				[IsReadOnly]
				[CompilerGenerated]
				get
				{
					return _003Cdistance_003Ek__BackingField;
				}
			}

			public RaycastHitData(Graphic graphic, Vector3 worldHitPosition, Vector2 screenPosition, float distance)
			{
				//IL_000a: Unknown result type (might be due to invalid IL or missing references)
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				//IL_0011: Unknown result type (might be due to invalid IL or missing references)
				//IL_0019: Unknown result type (might be due to invalid IL or missing references)
				//IL_001f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0020: Unknown result type (might be due to invalid IL or missing references)
				_003Cgraphic_003Ek__BackingField = null;
				_003CworldHitPosition_003Ek__BackingField = default(Vector3);
				_003CscreenPosition_003Ek__BackingField = default(Vector2);
				_003Cdistance_003Ek__BackingField = 0f;
			}
		}

		[NonSerialized]
		private List<RaycastHitData> m_RaycastResultsCache;

		internal static InlinedArray<TrackedDeviceRaycaster> s_Instances;

		private static readonly List<RaycastHitData> s_SortedGraphics;

		[FormerlySerializedAs("ignoreReversedGraphics")]
		[SerializeField]
		private bool m_IgnoreReversedGraphics;

		[FormerlySerializedAs("checkFor2DOcclusion")]
		[SerializeField]
		private bool m_CheckFor2DOcclusion;

		[FormerlySerializedAs("checkFor3DOcclusion")]
		[SerializeField]
		private bool m_CheckFor3DOcclusion;

		[Tooltip("Maximum distance (in 3D world space) that rays are traced to find a hit.")]
		[SerializeField]
		private float m_MaxDistance;

		[SerializeField]
		private LayerMask m_BlockingMask;

		[NonSerialized]
		private Canvas m_Canvas;

		public override Camera eventCamera
		{
			get
			{
				return null;
			}
		}

		public LayerMask blockingMask
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(LayerMask);
			}
			set
			{
			}
		}

		public bool checkFor3DOcclusion
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public bool checkFor2DOcclusion
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public bool ignoreReversedGraphics
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public float maxDistance
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		private Canvas canvas
		{
			get
			{
				return null;
			}
		}

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
		}

		public override void Raycast(PointerEventData eventData, List<RaycastResult> resultAppendList)
		{
		}

		internal void PerformRaycast(ExtendedPointerEventData eventData, List<RaycastResult> resultAppendList)
		{
		}

		private void SortedRaycastGraphics(Canvas canvas, Ray ray, List<RaycastHitData> results)
		{
		}

		private static bool RayIntersectsRectTransform(RectTransform transform, Ray ray, out Vector3 worldPosition, out float distance)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			worldPosition = default(Vector3);
			distance = default(float);
			return false;
		}
	}
}
