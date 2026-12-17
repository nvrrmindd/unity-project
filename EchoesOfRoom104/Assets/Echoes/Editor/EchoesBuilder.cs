using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Echoes.EditorTools
{
    /// <summary>
    /// Editor-скрипт (в игру не попадает). Меню "Echoes of Room 104 → Build Full Project":
    /// настраивает картинки, создаёт предметы, префаб UI и собирает все сцены.
    /// Само содержание сцен (объекты и тексты) — в файле EchoesBuilder.Story.cs.
    /// </summary>
    public static partial class EchoesBuilder
    {
        private const string Root = "Assets/Echoes";
        private const string ArtFolder = Root + "/Art";
        private const string SceneFolder = Root + "/Scenes";

        private static readonly string[] SceneOrder = { "MainMenu", "Room104", "Bathroom", "Corridor", "Lobby", "Memory", "Hospital" };

        private static GameObject gameUIPrefab;
        private static AnimatorController flickerController;

        [MenuItem("Echoes of Room 104/Build Full Project")]
        public static void BuildAll()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

            ConfigureTextures();
            CreateItems();
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            gameUIPrefab = UIBuilder.BuildGameUIPrefab();
            flickerController = CreateFlickerAnimator();

            BuildScene("MainMenu", BuildMainMenu);
            BuildScene("Room104", BuildRoom104);
            BuildScene("Bathroom", BuildBathroom);
            BuildScene("Corridor", BuildCorridor);
            BuildScene("Lobby", BuildLobby);
            BuildScene("Memory", BuildMemory);
            BuildScene("Hospital", BuildHospital);

            var buildScenes = new List<EditorBuildSettingsScene>();
            foreach (string scene in SceneOrder) buildScenes.Add(new EditorBuildSettingsScene($"{SceneFolder}/{scene}.unity", true));
            EditorBuildSettings.scenes = buildScenes.ToArray();

            AssetDatabase.SaveAssets();
            EditorSceneManager.OpenScene($"{SceneFolder}/MainMenu.unity");
            Debug.Log("[Echoes] Done! Open MainMenu and press Play.");
        }

        private static void BuildScene(string sceneName, System.Action content)
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            CreateCamera();
            content();
            EditorTools.EnsureFolder(SceneFolder);
            EditorSceneManager.SaveScene(scene, $"{SceneFolder}/{sceneName}.unity");
        }

        // ---------- Импорт картинок ----------

        private static void ConfigureTextures()
        {
            foreach (string guid in AssetDatabase.FindAssets("t:Texture2D", new[] { ArtFolder }))
            {
                var importer = (TextureImporter)AssetImporter.GetAtPath(AssetDatabase.GUIDToAssetPath(guid));
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.spritePixelsPerUnit = 100;
                importer.alphaIsTransparency = true;
                importer.mipmapEnabled = false;
                importer.maxTextureSize = 2048;
                importer.SaveAndReimport();
            }

            foreach (string guid in AssetDatabase.FindAssets("t:Texture2D", new[] { Root + "/Resources/Cursors" }))
            {
                var importer = (TextureImporter)AssetImporter.GetAtPath(AssetDatabase.GUIDToAssetPath(guid));
                importer.textureType = TextureImporterType.Cursor;
                importer.SaveAndReimport();
            }
        }

        private static Sprite LoadSprite(string path) => AssetDatabase.LoadAssetAtPath<Sprite>($"{ArtFolder}/{path}.png");

        // ---------- Помощники для сцен ----------

        private static void CreateCamera()
        {
            var go = new GameObject("Main Camera") { tag = "MainCamera" };
            var cam = go.AddComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = 5.4f; // 1080 px / 100 px на юнит / 2
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Color.black;
            go.transform.position = new Vector3(0, 0, -10);
            go.AddComponent<AudioListener>();
            go.AddComponent<CameraFitter>();
        }

        /// <summary>Префаб интерфейса + настройки сцены (титр, мысль, музыка).</summary>
        private static void SceneSetup(string title, string thought, string music = Sounds.Ambient, float pitch = 1f)
        {
            PrefabUtility.InstantiatePrefab(gameUIPrefab);
            new GameObject("Scene Info").AddComponent<SceneInfo>()
                .With("title", title).With("firstThought", thought).With("music", music).With("musicPitch", pitch);
        }

        /// <summary>Картинка без взаимодействия (фон, свечение, слой состояния).</summary>
        private static SpriteRenderer Layer(string name, string spritePath, int order)
        {
            var renderer = new GameObject(name).AddComponent<SpriteRenderer>();
            renderer.sprite = LoadSprite(spritePath);
            renderer.sortingOrder = order;
            return renderer;
        }

        /// <summary>Кликабельный объект: картинка + коллайдер по форме картинки + Hotspot.</summary>
        private static Hotspot Spot(string name, string spritePath, int order, params string[] lines)
        {
            SpriteRenderer renderer = Layer(name, spritePath, order);
            renderer.gameObject.AddComponent<PolygonCollider2D>();
            return renderer.gameObject.AddComponent<Hotspot>().With("displayName", name).With("lines", lines);
        }

        /// <summary>Добавить объекту видимость по флагам (FlagVisibility).</summary>
        private static T Visible<T>(this T component, string showWhen, string hideWhen = null) where T : Component
        {
            component.gameObject.AddComponent<FlagVisibility>().With("showWhenFlag", showWhen).With("hideWhenFlag", hideWhen);
            return component;
        }

        /// <summary>Свечение, которое мерцает через Animator (лампа, свет в коридоре, монитор).</summary>
        private static void FlickeringGlow(string name, string spritePath, int order, Vector2 interval)
        {
            SpriteRenderer glow = Layer(name, spritePath, order);
            glow.gameObject.AddComponent<Animator>().runtimeAnimatorController = flickerController;
            glow.gameObject.AddComponent<LampFlicker>().With("intervalRange", interval);
        }

        // ---------- Предметы ----------

        private static void CreateItems()
        {
            string dataFolder = Root + "/Data/Items";
            EditorTools.EnsureFolder(dataFolder);
            EditorTools.EnsureFolder(Root + "/Resources");

            var items = new List<ItemData>();
            foreach (string[] d in ItemDefinitions())
            {
                // d = id, name, description, icon, combineWith, combineResult, combineText
                string path = $"{dataFolder}/{d[0]}.asset";
                var item = AssetDatabase.LoadAssetAtPath<ItemData>(path);
                if (item == null)
                {
                    item = ScriptableObject.CreateInstance<ItemData>();
                    AssetDatabase.CreateAsset(item, path);
                }
                item.Setup(d[0], d[1], d[2], LoadSprite("Items/" + d[3]),
                    d.Length > 4 ? d[4] : null, d.Length > 5 ? d[5] : null, d.Length > 6 ? d[6] : null);
                EditorUtility.SetDirty(item);
                items.Add(item);
            }

            string databasePath = $"{Root}/Resources/{ItemDatabase.ResourcePath}.asset";
            var database = AssetDatabase.LoadAssetAtPath<ItemDatabase>(databasePath);
            if (database == null)
            {
                database = ScriptableObject.CreateInstance<ItemDatabase>();
                AssetDatabase.CreateAsset(database, databasePath);
            }
            database.Setup(items);
            EditorUtility.SetDirty(database);
            AssetDatabase.SaveAssets();
        }

        // ---------- Animator и частицы ----------

        /// <summary>Animator Controller: On (плавно «дышит») ↔ Flicker (мигает), переход по триггеру "Flicker".</summary>
        private static AnimatorController CreateFlickerAnimator()
        {
            string folder = Root + "/Animations";
            EditorTools.EnsureFolder(folder);

            AnimationClip onClip = AlphaClip(folder, "Glow_On", true,
                new Keyframe(0f, 0.8f), new Keyframe(1.5f, 1f), new Keyframe(3f, 0.8f));
            AnimationClip flickerClip = AlphaClip(folder, "Glow_Flicker", false,
                new Keyframe(0f, 1f), new Keyframe(0.05f, 0.1f), new Keyframe(0.1f, 0.9f), new Keyframe(0.18f, 0f),
                new Keyframe(0.32f, 0f), new Keyframe(0.37f, 0.8f), new Keyframe(0.44f, 0.15f), new Keyframe(0.6f, 1f));

            string path = folder + "/Glow.controller";
            AssetDatabase.DeleteAsset(path);
            AnimatorController controller = AnimatorController.CreateAnimatorControllerAtPath(path);
            controller.AddParameter("Flicker", AnimatorControllerParameterType.Trigger);

            AnimatorStateMachine machine = controller.layers[0].stateMachine;
            AnimatorState on = machine.AddState("On");
            on.motion = onClip;
            AnimatorState flicker = machine.AddState("Flicker");
            flicker.motion = flickerClip;
            machine.defaultState = on;

            AnimatorStateTransition toFlicker = on.AddTransition(flicker);
            toFlicker.hasExitTime = false;
            toFlicker.duration = 0f;
            toFlicker.AddCondition(AnimatorConditionMode.If, 0f, "Flicker");

            AnimatorStateTransition back = flicker.AddTransition(on);
            back.hasExitTime = true;
            back.exitTime = 1f;
            back.duration = 0f;
            return controller;
        }

        private static AnimationClip AlphaClip(string folder, string clipName, bool loop, params Keyframe[] keys)
        {
            string path = $"{folder}/{clipName}.anim";
            AssetDatabase.DeleteAsset(path);
            var clip = new AnimationClip();
            AnimationUtility.SetEditorCurve(clip, EditorCurveBinding.FloatCurve("", typeof(SpriteRenderer), "m_Color.a"), new AnimationCurve(keys));
            AnimationClipSettings settings = AnimationUtility.GetAnimationClipSettings(clip);
            settings.loopTime = loop;
            AnimationUtility.SetAnimationClipSettings(clip, settings);
            AssetDatabase.CreateAsset(clip, path);
            return clip;
        }

        private static Material ParticleMaterial()
        {
            string folder = Root + "/Materials";
            EditorTools.EnsureFolder(folder);
            string path = folder + "/Particle.mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null)
            {
                material = new Material(Shader.Find("Sprites/Default")); // работает и в Built-in, и в URP
                AssetDatabase.CreateAsset(material, path);
            }
            material.mainTexture = AssetDatabase.LoadAssetAtPath<Texture2D>($"{ArtFolder}/Common/dust.png");
            EditorUtility.SetDirty(material);
            return material;
        }

        /// <summary>Пылинки в свете лампы.</summary>
        private static void Dust(Vector3 position)
        {
            var go = new GameObject("Dust Particles");
            go.transform.position = position;
            var ps = go.AddComponent<ParticleSystem>();

            ParticleSystem.MainModule main = ps.main;
            main.prewarm = true;
            main.startLifetime = new ParticleSystem.MinMaxCurve(4f, 7f);
            main.startSpeed = 0f;
            main.startSize = new ParticleSystem.MinMaxCurve(0.03f, 0.08f);
            main.startColor = new Color(1f, 0.88f, 0.6f, 0.7f);
            main.gravityModifier = -0.004f;
            main.simulationSpace = ParticleSystemSimulationSpace.World;

            ParticleSystem.EmissionModule emission = ps.emission;
            emission.rateOverTime = 10f;
            ParticleSystem.ShapeModule shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = new Vector3(2.6f, 1.6f, 0.05f);
            ParticleSystem.NoiseModule noise = ps.noise;
            noise.enabled = true;
            noise.strength = 0.15f;
            noise.frequency = 0.3f;
            FadeInOut(ps);

            var renderer = go.GetComponent<ParticleSystemRenderer>();
            renderer.sortingOrder = 21;
            renderer.sharedMaterial = ParticleMaterial();
        }

        /// <summary>Дождь: частицы падают сверху и вытягиваются в черточки (Stretched Billboard).</summary>
        private static void Rain()
        {
            var go = new GameObject("Rain Particles");
            go.transform.position = new Vector3(0, 6.5f, 0);
            var ps = go.AddComponent<ParticleSystem>();

            ParticleSystem.MainModule main = ps.main;
            main.prewarm = true;
            main.startLifetime = 1.3f;
            main.startSpeed = 11f;
            main.startSize = new ParticleSystem.MinMaxCurve(0.02f, 0.04f);
            main.startColor = new Color(0.7f, 0.8f, 0.95f, 0.5f);
            main.maxParticles = 1500;
            main.simulationSpace = ParticleSystemSimulationSpace.World;

            ParticleSystem.EmissionModule emission = ps.emission;
            emission.rateOverTime = 600f;
            ParticleSystem.ShapeModule shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = new Vector3(22f, 0.1f, 0.1f);
            shape.rotation = new Vector3(90f, 0f, 0f); // излучать вниз

            var renderer = go.GetComponent<ParticleSystemRenderer>();
            renderer.renderMode = ParticleSystemRenderMode.Stretch;
            renderer.velocityScale = 0.06f;
            renderer.lengthScale = 1f;
            renderer.sortingOrder = 40;
            renderer.sharedMaterial = ParticleMaterial();
        }

        private static void FadeInOut(ParticleSystem ps)
        {
            var fade = new Gradient();
            fade.SetKeys(
                new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.3f), new GradientAlphaKey(1f, 0.7f), new GradientAlphaKey(0f, 1f) });
            ParticleSystem.ColorOverLifetimeModule color = ps.colorOverLifetime;
            color.enabled = true;
            color.color = fade;
        }
    }
}
