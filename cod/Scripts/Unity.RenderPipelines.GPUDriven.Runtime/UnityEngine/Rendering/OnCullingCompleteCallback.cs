using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Unity.Jobs;

namespace UnityEngine.Rendering
{
	internal delegate void OnCullingCompleteCallback(JobHandle jobHandle, [In][IsReadOnly] ref BatchCullingContext cullingContext, [In][IsReadOnly] ref BatchCullingOutput cullingOutput);
}
