using System;
using System.Collections.Generic;
using UnityEngine.EventSystems;
using UnityEngine.Serialization;

namespace UnityEngine.UI
{
	[AddComponentMenu("Event/Graphic Raycaster")]
	[RequireComponent(typeof(Canvas))]
	public class GraphicRaycaster : BaseRaycaster
	{
		public enum BlockingObjects
		{
			None = 0,
			TwoD = 1,
			ThreeD = 2,
			All = 3
		}

		protected const int kNoEventMaskSet = -1;

		[FormerlySerializedAs("ignoreReversedGraphics")]
		[SerializeField]
		private bool m_IgnoreReversedGraphics;

		[FormerlySerializedAs("blockingObjects")]
		[SerializeField]
		private BlockingObjects m_BlockingObjects;

		[SerializeField]
		protected LayerMask m_BlockingMask;

		private Canvas m_Canvas;

		[NonSerialized]
		private List<Graphic> m_RaycastResults;

		[NonSerialized]
		private static readonly List<Graphic> s_SortedGraphics;

		public override int sortOrderPriority
		{
			get
			{
				return 0;
			}
		}

		public override int renderOrderPriority
		{
			get
			{
				return 0;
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

		public BlockingObjects blockingObjects
		{
			get
			{
				return BlockingObjects.None;
			}
			set
			{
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

		private Canvas canvas
		{
			get
			{
				return null;
			}
		}

		public override Camera eventCamera
		{
			get
			{
				return null;
			}
		}

		protected GraphicRaycaster()
		{
		}

		public override void Raycast(PointerEventData eventData, List<RaycastResult> resultAppendList)
		{
		}

		private static void Raycast(Canvas canvas, Camera eventCamera, Vector2 pointerPosition, IList<Graphic> foundGraphics, List<Graphic> results)
		{
		}
	}
}
