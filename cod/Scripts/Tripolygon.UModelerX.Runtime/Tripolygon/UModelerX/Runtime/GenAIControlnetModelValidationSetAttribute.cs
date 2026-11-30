using System.Collections;
using Tripolygon.UModeler.Models;

namespace Tripolygon.UModelerX.Runtime
{
	internal class GenAIControlnetModelValidationSetAttribute : ValidationSetAttribute
	{
		public static void SetModelList(string[] items)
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
