using System.Collections.Generic;
using UnityEngine;

namespace Rob.Practice
{
    internal sealed class RangeLayout
    {
        public const float HazardStart = -2.5f;
        const float Radius = 0.66f;
        readonly Transform root;
        readonly Material surface;
        readonly MaterialPropertyBlock properties = new MaterialPropertyBlock();
        readonly List<Target> targets = new List<Target>();
        float phase;

        sealed class Target
        {
            public Transform face;
            public Vector3 home;
            public float cooldown;
        }

        public RangeLayout(Transform root, Material surface)
        {
            this.root = root;
            this.surface = surface;
            var wall = new Color(0.16f, 0.22f, 0.26f);
            var rail = new Color(0.29f, 0.38f, 0.41f);
            Box("Floor", new Vector3(0, -0.15f, 4), new Vector3(23, 0.3f, 33), wall);
            Box("Back wall", new Vector3(0, 3.5f, 20), new Vector3(23, 7, 0.3f), wall);
            for (int x = -10; x <= 10; x += 2)
                Box("Wall seam", new Vector3(x, 3.5f, 19.82f), new Vector3(0.03f, 7, 0.04f), rail);
            for (int z = -9; z < 20; z += 3)
                Box("Lane line", new Vector3(0, 0.012f, z), new Vector3(22, 0.016f, 0.045f), rail);
            Box("Hazard", new Vector3(0, 0.025f, HazardStart + 1.25f),
                new Vector3(22, 0.018f, 2.5f), new Color(0.60f, 0.24f, 0.12f));
            AddTarget(-4.0f, 1.35f, 5);
            AddTarget(2.7f, 2.15f, 7);
            AddTarget(-0.8f, 2.7f, 11);
            AddTarget(-5.8f, 2.2f, 14);
            AddTarget(5.8f, 1.65f, 16);
        }

        Transform Shape(string name, PrimitiveType shape, Transform parent, Vector3 position,
            Vector3 scale, Color color)
        {
            var obj = GameObject.CreatePrimitive(shape);
            obj.name = name;
            obj.transform.SetParent(parent, false);
            obj.transform.localPosition = position;
            obj.transform.localScale = scale;
            if (obj.TryGetComponent<Collider>(out var collider)) collider.enabled = false;
            var renderer = obj.GetComponent<MeshRenderer>();
            renderer.sharedMaterial = surface;
            properties.SetColor("_Color", color);
            renderer.SetPropertyBlock(properties);
            return obj.transform;
        }

        void Box(string name, Vector3 center, Vector3 size, Color color)
        {
            Shape(name, PrimitiveType.Cube, root, center, size, color);
        }

        void AddTarget(float x, float y, float z)
        {
            var face = new GameObject("Target " + (targets.Count + 1)).transform;
            face.SetParent(root, false);
            face.localPosition = new Vector3(x, y, z);
            var red = new Color(0.94f, 0.33f, 0.14f);
            var cream = new Color(0.94f, 0.90f, 0.76f);
            for (int ring = 0; ring < 5; ring++)
            {
                float diameter = 2f * Radius * (5 - ring) / 5f;
                var disc = Shape("Ring", PrimitiveType.Cylinder, face, Vector3.back * (0.012f * ring),
                    new Vector3(diameter, 0.006f, diameter), ring % 2 == 0 ? red : cream);
                disc.localRotation = Quaternion.Euler(90f, 0f, 0f);
            }
            targets.Add(new Target { face = face, home = face.localPosition });
        }

        public void Tick(float dt, bool moving)
        {
            if (moving) phase += dt;
            for (int i = 0; i < targets.Count; i++)
            {
                var target = targets[i];
                target.face.localPosition = target.home + Vector3.right * (1.1f * Mathf.Sin(phase + i * 1.7f));
                if (target.cooldown <= 0f) continue;
                target.cooldown = Mathf.Max(0f, target.cooldown - dt);
                if (target.cooldown == 0f) target.face.gameObject.SetActive(true);
            }
        }

        public bool Hit(Ray sight)
        {
            Target closest = null;
            float nearest = float.PositiveInfinity;
            if (sight.direction.z <= 0f) return false;
            foreach (var target in targets)
            {
                if (target.cooldown > 0f) continue;
                Vector3 center = target.face.position;
                float distance = (center.z - sight.origin.z) / sight.direction.z;
                if (distance <= 0f || distance >= nearest) continue;
                Vector3 offset = sight.GetPoint(distance) - center;
                if (offset.sqrMagnitude > Radius * Radius) continue;
                nearest = distance;
                closest = target;
            }
            if (closest == null) return false;
            closest.cooldown = 0.9f;
            closest.face.gameObject.SetActive(false);
            return true;
        }

        public void Reset()
        {
            phase = 0f;
            foreach (var target in targets)
            {
                target.cooldown = 0f;
                target.face.gameObject.SetActive(true);
            }
            Tick(0f, false);
        }
    }
}
