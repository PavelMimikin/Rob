using System;
using Framework.Replication.Clock;
using Framework.Replication.Data;
using Framework.Replication.DataObserver;
using Framework.Replication.Serializer.Value.Read;
using Framework.Value.Values;

namespace Game.Global.PlayerPrefsFile
{
	public abstract class SerializedModel<TData> : ISerializedModel where TData : IData
	{
		private readonly ReplicationClock _replicationClock;

		private static readonly ReadValueSerializer _readValueSerializer;

		protected readonly TData _data;

		private readonly IDataObserver _observer;

		private bool _initialized;

		private bool _isDirty;

		string ISerializedModel.DebugName
		{
			get
			{
				return null;
			}
		}

		public bool IsInitialized
		{
			get
			{
				return false;
			}
		}

		bool ISerializedModel.IsDirty
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		protected SerializedModel(Func<TData> dataFactory)
		{
		}

		public void SetInitialized()
		{
		}

		private void MarkDirty()
		{
		}

		bool ISerializedModel.Deserialize(IValue value)
		{
			return false;
		}

		IValue ISerializedModel.Serialize()
		{
			return null;
		}
	}
}
