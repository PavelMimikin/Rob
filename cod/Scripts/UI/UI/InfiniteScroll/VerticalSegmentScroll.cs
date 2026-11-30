using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace UI.InfiniteScroll
{
	public class VerticalSegmentScroll<TData> : UIBehaviour, IInitializePotentialDragHandler, IEventSystemHandler, IBeginDragHandler, IEndDragHandler, IDragHandler, IScrollHandler
	{
		public delegate void Build(TData data, out RectTransform rect);

		public delegate void Destroy(TData data);

		private struct Data
		{
			public FillState State;

			public TData Model;

			public RectTransform Rt;

			public float PlaceholderHeight;

			public float Spacing;

			public float GetHeight()
			{
				return 0f;
			}
		}

		public enum FillState
		{
			Placeholder = 0,
			RealView = 1
		}

		public enum MovementType
		{
			Unrestricted = 0,
			Elastic = 1,
			Clamped = 2
		}

		public enum ScrollbarVisibility
		{
			Permanent = 0,
			AutoHide = 1
		}

		[SerializeField]
		private RectTransform _viewport;

		[SerializeField]
		private RectTransform _content;

		[SerializeField]
		private float _placeholderLength;

		[SerializeField]
		private float _spacing;

		[SerializeField]
		[Space]
		private bool _inertia;

		[SerializeField]
		private float _elasticity;

		[SerializeField]
		private MovementType _movementType;

		[SerializeField]
		private float _decelerationRate;

		[SerializeField]
		private float _scrollSensitivity;

		[SerializeField]
		private ScrollbarVisibility _scrollbarVisibility;

		[SerializeField]
		private Scrollbar _scrollbar;

		[SerializeField]
		[Range(0f, 1f)]
		private float _minScrollSize;

		private SlidingSegmentTree _slidingSegmentTree;

		private bool _isDragged;

		private bool _isScrolled;

		private bool _relocate;

		private bool _isScrollbarDirty;

		private float _velocity;

		private Bounds _viewportBounds;

		private Vector2 _wasPosition;

		private int _endBoundIndex;

		private int _startBoundIndex;

		private Vector2 _cursorDragStartPosition;

		private Vector2 _contentDragStartAnchoredPosition;

		private bool _setNormalizedPositionOnRebuild;

		private float _normalizedPositionOnRebuild;

		private SlidingList<Data> _data;

		private SlidingSegmentTree _tree;

		private Build _build;

		private Destroy _destroy;

		public bool IsInited
		{
			get
			{
				return false;
			}
		}

		public bool IsAtEnd
		{
			get
			{
				return false;
			}
		}

		public float NormalizedPosition
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public void InitData(IEnumerable<TData> collection, int capacity, Build build, Destroy destroy)
		{
		}

		public void SetNormalizedPositionOnRebuild(float np)
		{
		}

		public void ClearData()
		{
		}

		private float GetHeightByIndex(int index)
		{
			return 0f;
		}

		public void Enqueue(TData data)
		{
		}

		private void Add(TData data, float spacing)
		{
		}

		private void UpdateBounds()
		{
		}

		private void EnsureItemsVisibilityNearPivot()
		{
		}

		private float GetPivotingPosition()
		{
			return 0f;
		}

		private void Release(int index)
		{
		}

		private void Instantiate(int index)
		{
		}

		void IInitializePotentialDragHandler.OnInitializePotentialDrag(PointerEventData eventData)
		{
		}

		void IBeginDragHandler.OnBeginDrag(PointerEventData eventData)
		{
		}

		void IDragHandler.OnDrag(PointerEventData eventData)
		{
		}

		void IEndDragHandler.OnEndDrag(PointerEventData eventData)
		{
		}

		void IScrollHandler.OnScroll(PointerEventData eventData)
		{
		}

		private void LateUpdate()
		{
		}

		private void Relocate()
		{
		}

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
		}

		private void SetNormalizedPosition(float np)
		{
		}

		public void ResolveScrolling()
		{
		}

		private void UpdateScrollbars()
		{
		}

		private float CalculateOffset(float delta)
		{
			return 0f;
		}

		private float InternalCalculateOffset(MovementType movementType, float delta)
		{
			return 0f;
		}

		private static float RubberDelta(float overStretching, float viewSize)
		{
			return 0f;
		}
	}
}
