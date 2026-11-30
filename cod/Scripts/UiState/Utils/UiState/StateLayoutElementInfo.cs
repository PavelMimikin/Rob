using System;
using UnityEngine;
using UnityEngine.UI;

namespace Utils.UiState
{
	[Serializable]
	public class StateLayoutElementInfo : StateBehaviourInfoBase<LayoutElement>
	{
		[SerializeField]
		private bool _ignoreLayout;

		[SerializeField]
		private float _minWidth;

		[SerializeField]
		private float _minHeight;

		[SerializeField]
		private float _preferredWidth;

		[SerializeField]
		private float _preferredHeight;

		[SerializeField]
		private float _flexibleWidth;

		[SerializeField]
		private float _flexibleHeight;

		public float MinWidth
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float MinHeight
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float PreferredWidth
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float PreferredHeight
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float FlexibleWidth
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float FlexibleHeight
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public override void Apply(LayoutElement target)
		{
		}

		public override void Take(LayoutElement target)
		{
		}
	}
}
