using System.Runtime.CompilerServices;

namespace Tripolygon.UModeler.Loggings
{
	public struct AppendContext
	{
		public string[] Tags
		{
			[IsReadOnly]
			get;
			set; }
	}
}
