using UnityEngine;

namespace IK
{
	public abstract class PoseBoneSerialized<T> : PoseBone<T>, ISerializationCallbackReceiver where T : struct
	{
		[SerializeField]
		private T _data;

		public T Data
		{
			get
			{
				return default(T);
			}
		}

		void ISerializationCallbackReceiver.OnBeforeSerialize()
		{
		}

		void ISerializationCallbackReceiver.OnAfterDeserialize()
		{
		}

		protected virtual void EnsureQuaternionContinuity(ref T data)
		{
		}

		protected Quaternion EnsureQuaternionContinuity(Quaternion q)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Quaternion);
		}
	}
}
