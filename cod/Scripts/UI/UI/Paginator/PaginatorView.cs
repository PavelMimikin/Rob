using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

namespace UI.Paginator
{
	public class PaginatorView : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class _003CAnimateContentPosition_003Ed__31 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public PaginatorView _003C_003E4__this;

			public Vector2 targetPosition;

			private Vector2 _003CstartPosition_003E5__2;

			private float _003CelapsedTime_003E5__3;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[DebuggerHidden]
			public _003CAnimateContentPosition_003Ed__31(int _003C_003E1__state)
			{
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}
		}

		private const float _animationDuration = 0.5f;

		[SerializeField]
		private RectTransform viewport;

		[SerializeField]
		private GridLayoutGroup gridLayout;

		[SerializeField]
		public List<PageIndicatorView> Indicators;

		private float _leftOffset;

		private float _rightOffset;

		private float _indicatorWidth;

		private float _indicatorsSpacing;

		private float _contentWidth;

		private int _selectedPage;

		private Coroutine _moveCoroutine;

		[field: SerializeField]
		public ClickButtonView PreviousButton { get; private set; }

		[field: SerializeField]
		public ClickButtonView NextButton { get; private set; }

		[field: SerializeField]
		public RectTransform Content { get; private set; }

		public List<PageIndicatorView> ActiveIndicators { get; private set; }

		private void Awake()
		{
		}

		public void SetTotalPages(int totalPages)
		{
		}

		public void SelectPage(int pageIndex)
		{
		}

		private void StartMoveCoroutine(Vector2 targetPosition)
		{
		}

		[IteratorStateMachine(typeof(_003CAnimateContentPosition_003Ed__31))]
		private IEnumerator AnimateContentPosition(Vector2 targetPosition)
		{
			return null;
		}

		private void UpdateIndicatorsStates()
		{
		}
	}
}
