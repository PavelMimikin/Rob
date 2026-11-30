using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	public abstract class OperatorModifier : UMXModifier
	{
		protected EdMesh modifierMesh;

		[SerializeField]
		protected EdBuildVersion buildVersion;

		[SerializeField]
		protected EdBuildVersion inBuildVersion;

		public ref EdBuildVersion BuildVersion
		{
			get
			{
				throw null;
			}
		}

		public ref EdBuildVersion InBuildVersion
		{
			get
			{
				throw null;
			}
		}

		public override EdBuildVersion ModifierBuildVersion
		{
			get
			{
				return default(EdBuildVersion);
			}
		}

		public EdMesh ModifierMesh
		{
			get
			{
				return null;
			}
		}

		protected override void OnInitialize()
		{
		}

		public abstract EdMesh Operate(EdMesh inputMesh, ref bool bTopologyChanged, ref EdBuildHint hint);

		public abstract EdMesh Operate(EdMesh inputMesh, EdBuildHint hint);

		public virtual void ResetCache()
		{
		}

		private EdBuildVersion BuildNextVersion(EdBuildVersion inBuildVersion, ref EdBuildHint hint)
		{
			return default(EdBuildVersion);
		}

		protected virtual void AdditionalCheck(ref EdBuildHint hint)
		{
		}

		public void OperateSource(ref EdBuildHint hint, SourceMesh inSourceMesh)
		{
		}
	}
}
