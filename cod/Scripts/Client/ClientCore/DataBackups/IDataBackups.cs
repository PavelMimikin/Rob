using System;
using Framework.Replication.Data;

namespace ClientCore.DataBackups
{
	public interface IDataBackups
	{
		ReadOnlyMemory<byte> this[long tickIndex] { get; }

		void CopyLast(long tickIndex);

		void Add(long tickIndex, IData data);

		void RemoveOld(long oldTickIndex);

		void Clear();

		bool TryGetLast(out long last);

		bool TryGetOldest(out long tickIndex);
	}
}
