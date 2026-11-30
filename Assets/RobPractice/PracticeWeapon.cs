using System;
using UnityEngine;
using UnityEngine.Rendering;

namespace Rob.Practice
{
    public sealed class PracticeWeapon : ScriptableObject
    {
        [Serializable]
        public struct Part
        {
            public Mesh mesh;
            public Vector3 position;
            public Quaternion rotation;
            public Vector3 scale;
            public Texture2D fixedTexture;
        }

        [Serializable]
        public struct Paint
        {
            public string label;
            public Texture2D texture;
        }

        public Part[] parts;
        public Paint[] paints;
    }

    internal sealed class WeaponView
    {
        readonly Transform mount;
        readonly Material surface;
        readonly MaterialPropertyBlock properties = new MaterialPropertyBlock();
        MeshRenderer[] renderers = Array.Empty<MeshRenderer>();
        Transform model;
        PracticeWeapon weapon;

        public float Radius { get; private set; } = 1f;

        public WeaponView(Transform mount, Material surface)
        {
            this.mount = mount;
            this.surface = surface;
        }

        public void Equip(PracticeWeapon next, int paint)
        {
            if (model != null)
            {
                model.gameObject.SetActive(false);
                UnityEngine.Object.Destroy(model.gameObject);
            }

            weapon = next;
            model = new GameObject(next.name).transform;
            model.SetParent(mount, false);
            renderers = new MeshRenderer[next.parts.Length];
            Bounds bounds = default;
            bool haveBounds = false;

            for (int i = 0; i < next.parts.Length; i++)
            {
                PracticeWeapon.Part part = next.parts[i];
                if (part.mesh == null) continue;
                var piece = new GameObject(part.mesh.name);
                piece.transform.SetParent(model, false);
                piece.transform.SetLocalPositionAndRotation(part.position, part.rotation);
                piece.transform.localScale = part.scale;
                piece.AddComponent<MeshFilter>().sharedMesh = part.mesh;
                var renderer = piece.AddComponent<MeshRenderer>();
                renderer.sharedMaterial = surface;
                renderer.shadowCastingMode = ShadowCastingMode.Off;
                renderers[i] = renderer;

                // Fit the assembled model around its pivot, including offset parts.
                Matrix4x4 matrix = Matrix4x4.TRS(part.position, part.rotation, part.scale);
                Bounds box = part.mesh.bounds;
                for (int corner = 0; corner < 8; corner++)
                {
                    var point = new Vector3(
                        (corner & 1) == 0 ? box.min.x : box.max.x,
                        (corner & 2) == 0 ? box.min.y : box.max.y,
                        (corner & 4) == 0 ? box.min.z : box.max.z);
                    point = matrix.MultiplyPoint3x4(point);
                    if (haveBounds) bounds.Encapsulate(point);
                    else { bounds = new Bounds(point, Vector3.zero); haveBounds = true; }
                }
            }

            float extent = Mathf.Max(bounds.size.x, Mathf.Max(bounds.size.y, bounds.size.z));
            float scale = 1f / Mathf.Max(0.001f, extent);
            Radius = Mathf.Max(0.001f, bounds.extents.magnitude * scale);
            model.localScale = Vector3.one * scale;
            model.localPosition = -bounds.center * scale;
            SetPaint(paint);
        }

        public void SetPaint(int index)
        {
            if (weapon == null || index < 0 || index >= weapon.paints.Length) return;
            Texture2D paint = weapon.paints[index].texture;
            for (int i = 0; i < renderers.Length; i++)
            {
                if (renderers[i] == null) continue;
                Texture2D texture = weapon.parts[i].fixedTexture;
                if (texture == null) texture = paint;
                properties.SetTexture("_MainTex", texture != null ? texture : Texture2D.whiteTexture);
                renderers[i].SetPropertyBlock(properties);
            }
        }
    }
}
