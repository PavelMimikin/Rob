using System.Collections.Generic;
using UnityEngine.Localization.Metadata;

namespace UnityEngine.Localization.Tables
{
	public class TableEntry : IMetadataCollection
	{
		private SharedTableData.SharedTableEntry m_SharedTableEntry;

		public LocalizationTable Table { get; internal set; }

		internal TableEntryData Data { get; set; }

		public SharedTableData.SharedTableEntry SharedEntry
		{
			get
			{
				return null;
			}
		}

		public string Key
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public long KeyId
		{
			get
			{
				return 0L;
			}
		}

		public string LocalizedValue
		{
			get
			{
				return null;
			}
		}

		public IList<IMetadata> MetadataEntries
		{
			get
			{
				return null;
			}
		}

		public TObject GetMetadata<TObject>() where TObject : IMetadata
		{
			return default(TObject);
		}

		public void GetMetadatas<TObject>(IList<TObject> foundItems) where TObject : IMetadata
		{
		}

		public IList<TObject> GetMetadatas<TObject>() where TObject : IMetadata
		{
			return null;
		}

		public bool HasTagMetadata<TShared>() where TShared : SharedTableEntryMetadata
		{
			return false;
		}

		public void AddTagMetadata<TShared>() where TShared : SharedTableEntryMetadata, new()
		{
		}

		public void AddSharedMetadata(SharedTableEntryMetadata md)
		{
		}

		public void AddSharedMetadata(SharedTableCollectionMetadata md)
		{
		}

		public void AddMetadata(IMetadata md)
		{
		}

		public void RemoveTagMetadata<TShared>() where TShared : SharedTableEntryMetadata
		{
		}

		public void RemoveSharedMetadata(SharedTableEntryMetadata md)
		{
		}

		public void RemoveSharedMetadata(SharedTableCollectionMetadata md)
		{
		}

		public bool RemoveMetadata(IMetadata md)
		{
			return false;
		}

		public bool Contains(IMetadata md)
		{
			return false;
		}

		public override string ToString()
		{
			return null;
		}
	}
}
