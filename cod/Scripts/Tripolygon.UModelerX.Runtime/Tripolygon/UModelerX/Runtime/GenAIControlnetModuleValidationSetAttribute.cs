using System.Collections;
using Tripolygon.UModeler.Models;

namespace Tripolygon.UModelerX.Runtime
{
	internal class GenAIControlnetModuleValidationSetAttribute : ValidationSetAttribute
	{
		public static void SetModuleList(string[] items)
		{
		}

		public override IEnumerable GetItems()
		{
			return null;
		}

		public override object Check(object value)
		{
			return null;
		}
	}
}
