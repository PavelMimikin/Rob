using System;
using UnityEngine;

namespace Utils.UiState
{
	[Serializable]
	public class StateAnimatorInfo : StateInfo<Animator>
	{
		[Serializable]
		public class ParameterInfo
		{
			[SerializeField]
			private string _name;

			[SerializeField]
			private AnimatorControllerParameterType _type;

			[SerializeField]
			private float _floatValue;

			[SerializeField]
			private int _intValue;

			[SerializeField]
			private bool _boolValue;

			private int _hash;

			public string Name
			{
				get
				{
					return null;
				}
				set
				{
				}
			}

			public AnimatorControllerParameterType Type
			{
				get
				{
					return (AnimatorControllerParameterType)0;
				}
				set
				{
				}
			}

			public float FloatValue
			{
				get
				{
					return 0f;
				}
				set
				{
				}
			}

			public int IntValue
			{
				get
				{
					return 0;
				}
				set
				{
				}
			}

			public bool BoolValue
			{
				get
				{
					return false;
				}
				set
				{
				}
			}

			public int Hash
			{
				get
				{
					return 0;
				}
			}

			public void Apply(Animator target)
			{
			}

			public void Take(Animator target)
			{
			}
		}

		[SerializeField]
		private string _playStateName;

		[SerializeField]
		private float _crossFadeDuration;

		[SerializeField]
		private ParameterInfo[] _parameters;

		public ParameterInfo[] Parameters
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public string PlayStateName
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public float CrossFadeDuration
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public override void Apply(Animator target)
		{
		}

		public override void Take(Animator target)
		{
		}
	}
}
