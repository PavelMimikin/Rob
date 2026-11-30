using System;
using System.Buffers;
using System.Collections.Generic;
using Framework.Core.BinaryStream;
using Framework.Replication.Data;
using Framework.Replication.Serializer.Binary.Write;

namespace ClientCore.DataBackups
{
	public class DataBackups : IDataBackups
	{
		private readonly Dictionary<long, IMemoryOwner<byte>> _backups;

		private readonly LinkedList<long> _ticks;

		private readonly Dictionary<IMemoryOwner<byte>, int> _backupsCounters;

		private readonly IWriteBinarySerializer _writeSerializer;

		private readonly IPooledBinaryWriteStream _writeStream;

		public ReadOnlyMemory<byte> this[long tickIndex]
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(ReadOnlyMemory<byte>);
			}
		}

		public DataBackups(IWriteBinarySerializer writeSerializer, IPooledBinaryWriteStream writeStream)
		{
		}

		private IMemoryOwner<byte> CreateBackup(IData data)
		{
			return null;
		}

		public void CopyLast(long tickIndex)
		{
		}

		public void Add(long tickIndex, IData data)
		{
		}

		private void Add(long tickIndex, IMemoryOwner<byte> backup)
		{
		}

		public void Clear()
		{
		}

		public void RemoveOld(long oldTickIndex)
		{
		}

		public bool TryGetLast(out long last)
		{
			last = default(long);
			return false;
		}

		public bool TryGetOldest(out long tickIndex)
		{
			tickIndex = default(long);
			return false;
		}
	}
}
