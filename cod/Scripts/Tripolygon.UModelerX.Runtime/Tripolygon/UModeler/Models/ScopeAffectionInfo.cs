using System.Runtime.CompilerServices;

namespace Tripolygon.UModeler.Models
{
	public struct ScopeAffectionInfo
	{
		public string Scope
		{
			[IsReadOnly]
			get;
			set; }

		public bool IsLazy
		{
			[IsReadOnly]
			get;
			set; }

		public int AdditionalCount
		{
			[IsReadOnly]
			get;
			set; }
	}
}
