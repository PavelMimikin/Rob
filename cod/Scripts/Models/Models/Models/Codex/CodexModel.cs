using Framework.Replication.Data.ReferenceMap;
using Models.Data;
using Models.References;

namespace Models.Models.Codex
{
	public class CodexModel
	{
		private readonly ReferenceMapData<CodexDescription, CodexEntryData> _codexData;

		public CodexEntryData this[CodexDescription page]
		{
			get
			{
				return null;
			}
		}

		public CodexModel(ReferenceMapData<CodexDescription, CodexEntryData> codexData)
		{
		}

		public bool TrySetEntryStarted(CodexDescription page)
		{
			return false;
		}

		public bool TrySetEntryFinished(CodexDescription page)
		{
			return false;
		}

		public void Reset()
		{
		}
	}
}
