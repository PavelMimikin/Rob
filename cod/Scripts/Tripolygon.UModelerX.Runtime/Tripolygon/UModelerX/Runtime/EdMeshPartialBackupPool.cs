using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class EdMeshPartialBackupPool<T> : IExtraPoolBackup, ISerializationCallbackReceiver where T : struct
	{
		public Dictionary<int, int> BackupDataIndices;

		[SerializeField]
		public T[] BackupDatas;

		[SerializeField]
		public EdElemHeader[] BackupHeaders;

		[SerializeField]
		public EdElemPool BackupPool;

		public EdMeshPartialBackupPool()
		{
		}

		public EdMeshPartialBackupPool(EdElemPool backupPool)
		{
		}

		public void Clear()
		{
		}

		public void SetCapacity(int capacity)
		{
		}

		public int Add(EdElemHeader header, T backupData)
		{
			return 0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public T Get(int elementID)
		{
			return default(T);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public ref T GetRef(int elementID)
		{
			throw null;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public int GetValueID(int elementID)
		{
			return 0;
		}

		public void UpdateIDHash()
		{
		}

		public void Backup(EdMesh edMesh, EdExtraPool extraPool, int id)
		{
		}

		void ISerializationCallbackReceiver.OnBeforeSerialize()
		{
		}

		void ISerializationCallbackReceiver.OnAfterDeserialize()
		{
		}

		void IExtraPoolBackup.SetPool(EdElemPool backupPool)
		{
		}

		EdElemPool IExtraPoolBackup.GetPool()
		{
			return null;
		}
	}
}
