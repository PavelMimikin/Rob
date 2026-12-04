using System;
using System.Collections.Generic;
using UnityEngine;

namespace Rob.Practice
{
    public sealed class PracticeRange : MonoBehaviour
    {
        const int Capacity = 12;
        const string Prefs = "Rob.LocalPractice.";
        static readonly string[] Tabs = { "Полигон", "Скинченджер" };
        static readonly Vector3 Spawn = new Vector3(0f, 1.65f, -7.5f);

        [SerializeField] Shader surfaceShader;
        [SerializeField] PracticeWeapon[] loadouts;
        readonly HashSet<KeyCode> held = new HashSet<KeyCode>();
        Camera view;
        Material surface;
        Transform weaponMount;
        GameObject stage;
        RangeLayout layout;
        WeaponView model;
        PracticeWeapon weapon;
        string[] weaponNames = Array.Empty<string>();
        string[] paints = Array.Empty<string>();
        int weaponIndex, paintIndex, tab;
        bool menu = true, god, infiniteAmmo, moving = true, autoRotate = true;
        float speed = 1f, tempo = 1f, fov = 60f, yaw = 70f;
        float hazardSeconds, nextShot, noticeUntil;
        int health = 100, rounds = Capacity, shots, hits;
        Vector3 checkpoint = Spawn;
        Vector2 scroll;
        string notice = "";

        bool Inspecting => menu && tab == 1;
        float UiScale => Mathf.Clamp(Screen.height / 760f, 0.70f, 1.5f);
        float UiWidth => Screen.width / UiScale;
        float UiHeight => Screen.height / UiScale;
        bool StackMenu => UiWidth < 660f;
        Rect Panel
        {
            get
            {
                float top = StackMenu ? Mathf.Max(50f, UiHeight * 0.52f) : 49f;
                float width = StackMenu ? UiWidth - 20f : 292f;
                return new Rect(10f, top, width, Mathf.Max(20f, UiHeight - top - 12f));
            }
        }

        void Awake()
        {
            if (surfaceShader == null)
            {
                Debug.LogError("Полигон: в сцене отсутствует PracticeSurface.shader.", this);
                enabled = false;
                return;
            }
            surface = new Material(surfaceShader);
            var cameraObject = new GameObject("Practice camera");
            cameraObject.transform.SetParent(transform, false);
            view = cameraObject.AddComponent<Camera>();
            view.clearFlags = CameraClearFlags.SolidColor;
            view.backgroundColor = new Color(0.08f, 0.12f, 0.15f);
            view.nearClipPlane = 0.03f;
            view.farClipPlane = 55f;
            view.transform.position = Spawn;
            stage = new GameObject("Range");
            stage.transform.SetParent(transform, false);
            layout = new RangeLayout(stage.transform, surface);
            layout.Reset();
            weaponMount = new GameObject("Equipped weapon").transform;
            weaponMount.SetParent(view.transform, false);
            model = new WeaponView(weaponMount, surface);
            loadouts = Array.FindAll(loadouts ?? Array.Empty<PracticeWeapon>(),
                item => item != null && item.paints != null && item.paints.Length > 0);
            weaponNames = Array.ConvertAll(loadouts, item => item.name);
            if (weaponNames.Length > 0)
            {
                int saved = Array.IndexOf(weaponNames, PlayerPrefs.GetString(Prefs + "Weapon", weaponNames[0]));
                SelectWeapon(Mathf.Max(0, saved));
            }
            UpdateView();
        }

        void SelectWeapon(int index)
        {
            weaponIndex = index;
            weapon = loadouts[index];
            paints = Array.ConvertAll(weapon.paints, p => p.label);
            string savedPaint = PlayerPrefs.GetString(Prefs + weapon.name, paints[0]);
            paintIndex = Mathf.Max(0, Array.IndexOf(paints, savedPaint));
            model.Equip(weapon, paintIndex);
            PlayerPrefs.SetString(Prefs + "Weapon", weapon.name);
            PlayerPrefs.Save();
        }

        void SelectPaint(int index)
        {
            paintIndex = index;
            model.SetPaint(index);
            PlayerPrefs.SetString(Prefs + weapon.name, paints[index]);
            PlayerPrefs.Save();
        }

        void Update()
        {
            UpdateView();
            if (Inspecting) return;
            float dt = Mathf.Min(Time.unscaledDeltaTime, 0.1f) * tempo;
            float x = Axis(KeyCode.D, KeyCode.RightArrow) - Axis(KeyCode.A, KeyCode.LeftArrow);
            float z = Axis(KeyCode.W, KeyCode.UpArrow) - Axis(KeyCode.S, KeyCode.DownArrow);
            Vector3 delta = Vector3.ClampMagnitude(new Vector3(x, 0f, z), 1f);
            Vector3 pos = view.transform.position + delta * (4f * speed * dt);
            pos.x = Mathf.Clamp(pos.x, -6f, 6f);
            pos.z = Mathf.Clamp(pos.z, -10f, -0.1f);
            view.transform.position = pos;
            layout.Tick(dt, moving);
            nextShot = Mathf.Max(0f, nextShot - dt);
            if (pos.z < RangeLayout.HazardStart || god)
            {
                hazardSeconds = 0f;
                return;
            }
            hazardSeconds += dt;
            if (hazardSeconds < 1f) return;
            hazardSeconds -= 1f;
            health -= 20;
            if (health > 0) return;
            Respawn();
            Notify("Возрождение на старте");
        }

        int Axis(KeyCode key, KeyCode arrow) => held.Contains(key) || held.Contains(arrow) ? 1 : 0;

        void UpdateView()
        {
            float left = menu && !StackMenu ? (Panel.xMax + 10f) / UiWidth : 0f;
            float bottom = menu && StackMenu ? 1f - Panel.y / UiHeight : 0f;
            view.rect = new Rect(left, bottom, 1f - left, 1f - bottom);
            view.aspect = (float)Mathf.Max(1, view.pixelWidth) / Mathf.Max(1, view.pixelHeight);
            view.fieldOfView = fov;
            if (stage.activeSelf == Inspecting) stage.SetActive(!Inspecting);
            if (Inspecting && autoRotate)
                yaw = Mathf.Repeat(yaw + Mathf.Min(Time.unscaledDeltaTime, 0.1f) * 23f, 360f);
            const float depth = 1.05f;
            float height = 2f * depth * Mathf.Tan(fov * Mathf.Deg2Rad * 0.5f);
            float width = height * view.aspect;
            Vector3 viewport = Inspecting ? new Vector3(0.5f, 0.50f, depth) : new Vector3(0.77f, 0.16f, depth);
            weaponMount.position = view.ViewportToWorldPoint(viewport);
            weaponMount.localRotation = Inspecting ? Quaternion.Euler(-8f, yaw, 0f) : Quaternion.Euler(-6f, -27f, -5f);
            float fill = Inspecting ? 0.77f : 0.39f;
            float desiredSize = fill * Mathf.Min(width, height * 1.55f);
            // Leave room for the tip when a long model rotates toward the camera.
            float maxSize = (depth - 2f * view.nearClipPlane) / model.Radius;
            weaponMount.localScale = Vector3.one * Mathf.Min(desiredSize, maxSize);
        }

        void Shoot(Vector2 pixel)
        {
            if (Inspecting || nextShot > 0f || !view.pixelRect.Contains(pixel)) return;
            if (!infiniteAmmo && rounds == 0)
            {
                Notify("Магазин пуст. Нажми R");
                return;
            }
            if (!infiniteAmmo) rounds--;
            nextShot = 0.13f;
            shots++;
            bool hit = layout.Hit(view.ScreenPointToRay(pixel));
            if (hit) hits++;
            Notify(hit ? "Попадание" : "Промах");
        }

        void Respawn()
        {
            view.transform.position = Spawn;
            health = 100;
            rounds = Capacity;
            nextShot = hazardSeconds = 0f;
        }

        void ResetRound()
        {
            Respawn();
            shots = hits = 0;
            checkpoint = Spawn;
            layout.Reset();
            Notify("Раунд начат заново");
        }

        void Reload()
        {
            rounds = Capacity;
            Notify("Магазин полон");
        }

        void Notify(string text)
        {
            notice = text;
            noticeUntil = Time.unscaledTime + 1.5f;
        }

        void OnApplicationFocus(bool focus) { if (!focus) held.Clear(); }
        void OnDestroy() { if (surface != null) Destroy(surface); }

        void ReadKey(Event e)
        {
            if (e.type == EventType.KeyUp) { held.Remove(e.keyCode); return; }
            if (e.type != EventType.KeyDown || e.keyCode == KeyCode.None || !held.Add(e.keyCode)) return;
            switch (e.keyCode)
            {
                case KeyCode.F1: menu = !menu; e.Use(); break;
                case KeyCode.R: if (!Inspecting) Reload(); e.Use(); break;
            }
        }

        void OnGUI()
        {
            Event e = Event.current;
            ReadKey(e);
            Vector2 pointer = e.mousePosition;
            Vector2 logical = pointer / UiScale;
            var oldMatrix = GUI.matrix;
            GUI.matrix = Matrix4x4.Scale(new Vector3(UiScale, UiScale, 1f));
            if (GUI.Button(new Rect(10, 10, 128, 31), menu ? "Скрыть меню · F1" : "Меню · F1")) menu = !menu;
            string ammo = infiniteAmmo ? "∞" : rounds + "/" + Capacity;
            GUI.Box(new Rect(144, 10, Mathf.Max(20f, Mathf.Min(UiWidth - 154f, 425f)), 31),
                $"HP {health}    •    Патроны {ammo}    •    Попадания {hits}/{shots}");
            if (menu)
            {
                GUILayout.BeginArea(Panel, GUI.skin.box);
                int nextTab = GUILayout.Toolbar(tab, Tabs);
                if (nextTab != tab) { tab = nextTab; scroll = Vector2.zero; }
                scroll = GUILayout.BeginScrollView(scroll);
                if (Inspecting) DrawSkins(); else DrawPractice();
                GUILayout.EndScrollView();
                GUILayout.EndArea();
            }
            float hintX = menu && !StackMenu ? Panel.xMax + 10f : 10f;
            float hintY = menu && StackMenu ? Panel.y - 30f : UiHeight - 35f;
            string hint = Time.unscaledTime < noticeUntil ? notice :
                Inspecting ? "Осмотр модели" :
                view.transform.position.z >= RangeLayout.HazardStart ? "Опасная зона · −20 HP/с" :
                "ЛКМ по мишени  ·  WASD или стрелки  ·  R — перезарядка";
            var hintBox = new Rect(hintX, hintY, Mathf.Min(420, UiWidth - hintX - 10), 25);
            GUI.Box(hintBox, hint);
            GUI.matrix = oldMatrix;
            if (e.type == EventType.MouseDown && e.button == 0 && logical.y > 45f &&
                !hintBox.Contains(logical) && !(menu && Panel.Contains(logical)))
            {
                Shoot(new Vector2(pointer.x, Screen.height - pointer.y));
                e.Use();
            }
        }

        void DrawPractice()
        {
            GUILayout.Space(6);
            god = GUILayout.Toggle(god, " Неуязвимость");
            infiniteAmmo = GUILayout.Toggle(infiniteAmmo, " Бесконечные патроны");
            moving = GUILayout.Toggle(moving, " Движение мишеней");
            speed = Slider("Скорость движения", speed, 1f, 3f, "×");
            tempo = Slider("Темп симуляции", tempo, 0.25f, 2f, "×");
            fov = Slider("Поле зрения", fov, 40f, 85f, "°", 0);
            GUILayout.BeginHorizontal();
            if (GUILayout.Button("Восстановить HP"))
            {
                health = 100;
                hazardSeconds = 0f;
                Notify("Здоровье восстановлено");
            }
            if (GUILayout.Button("Перезарядить")) Reload();
            GUILayout.EndHorizontal();
            GUILayout.Space(7);
            if (GUILayout.Button("Запомнить позицию"))
            {
                checkpoint = view.transform.position;
                Notify("Позиция сохранена");
            }
            if (GUILayout.Button("Вернуться к позиции"))
            {
                view.transform.position = checkpoint;
                hazardSeconds = 0f;
                Notify("Возврат к отметке");
            }
            if (GUILayout.Button("Начать раунд заново")) ResetRound();
            GUILayout.Space(8);
            GUILayout.Label("ЛКМ по мишени. WASD или стрелки — движение. R — перезарядка. На оранжевой полосе снимается 20 HP за секунду.");
        }

        void DrawSkins()
        {
            GUILayout.Space(6);
            if (weapon == null) { GUILayout.Label("Каталог оружия недоступен."); return; }
            int next = GUILayout.Toolbar(weaponIndex, weaponNames);
            if (next != weaponIndex) SelectWeapon(next);
            GUILayout.Label("Раскраска");
            int paint = GUILayout.SelectionGrid(paintIndex, paints, 3);
            if (paint != paintIndex) SelectPaint(paint);
            GUILayout.Space(8);
            autoRotate = GUILayout.Toggle(autoRotate, " Автоповорот");
            float angle = Slider("Поворот", yaw, 0f, 360f, "°", 0);
            if (angle != yaw) { yaw = angle; autoRotate = false; }
            if (GUILayout.Button("Вернуться на полигон")) { tab = 0; scroll = Vector2.zero; }
        }

        static float Slider(string caption, float value, float min, float max, string unit, int digits = 1)
        {
            GUILayout.Label(caption + "   " + value.ToString("F" + digits) + unit);
            return GUILayout.HorizontalSlider(value, min, max);
        }
    }
}
