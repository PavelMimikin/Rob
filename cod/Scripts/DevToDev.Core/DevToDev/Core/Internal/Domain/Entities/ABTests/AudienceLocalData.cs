using System.Runtime.CompilerServices;

namespace DevToDev.Core.Internal.Domain.Entities.ABTests
{
	internal struct AudienceLocalData
	{
		public double? DisplayDiagonal
		{
			[IsReadOnly]
			get;
			set; }

		public string Country
		{
			[IsReadOnly]
			get;
			set; }

		public string Language
		{
			[IsReadOnly]
			get;
			set; }

		public int UserLevel
		{
			[IsReadOnly]
			get;
			set; }
	}
}
