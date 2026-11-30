using System.Runtime.CompilerServices;

namespace Tripolygon.UModelerX.Runtime
{
	public class UModelerXCurveSelectionData
	{
		public delegate void SelectionChangedEventHandler();

		private int[] selectPoints;

		public int[] SelectPoints
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public event SelectionChangedEventHandler SelectionChanged
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public void OnSelectedChanged()
		{
		}
	}
}
