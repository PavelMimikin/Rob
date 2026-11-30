using System.Collections;
using Tripolygon.UModeler.Models;

namespace Tripolygon.UModelerX.Runtime
{
	internal class GenAISamplerValidationSetAttribute : ValidationSetAttribute
	{
		public static void SetSamplers(string[] samples)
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
