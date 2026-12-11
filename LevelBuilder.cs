
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace LanternTale.EditorTools
{
    // Menu: Lantern Tale > Sahneyi Kur
    // Asagidaki metin haritadan kuplerle bir sahne kurar ve Assets/LanternTale/Scenes/Game.unity olarak kaydeder.
    // '#' duvar, '.' zemin, '@' oyuncu, 'S' golge, 'o' yag sisesi, 'X' cikis
    public static class LevelBuilder
    {
        private const string Root = "Assets/LanternTale";
        private const string MatFolder = Root + "/Materials";
        private const string SceneFolder = Root + "/Scenes";
        private const string ScenePath = SceneFolder + "/Game.unity";

        private static readonly string[] Level =
        {
            "##############################",
            "#@.....#..........#.........o#",
            "#......#..o.......#..........#",
            "#..o...#.....S....#....###...#",
            "#......####...........#S.....#",
            "#.............o.......#......#",
            "#####.....#######.....#..o...#",
            "#.........#.....#............#",
            "#..S......#..o..#.....####...#",
            "#.....o...#.....#........#...#",
            "#.........###.###...S....#...#",
            "#.o..................o...#..X#",
            "##############################"
        };

        [MenuItem("Lantern Tale/Sahneyi Kur")]
        public static void Build()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            EnsureFolder(MatFolder);
            EnsureFolder(SceneFolder);

            Material floorMat = MakeMaterial("Floor", new Color(0.22f, 0.2f, 0.18f));
            Material wallMat = MakeMaterial("Wall", new Color(0.45f, 0.42f, 0.4f));
            Material playerMat = MakeMaterial("Player", new Color(0.95f, 0.85f, 0.6f));
            Material shadowMat = MakeMaterial("Shadow", new Color(0.35f, 0.1f, 0.55f));
            Material flaskMat = MakeMaterial("Flask", new Color(1f, 0.6f, 0.1f));
            Material exitMat = MakeMaterial("Exit", new Color(0.2f, 0.9f, 0.3f));

            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.05f, 0.05f, 0.08f);

            GameObject moonObj = new GameObject("Moon Light");
            Light moon = moonObj.AddComponent<Light>();
            moon.type = LightType.Directional;
            moon.intensity = 0.1f;
            moon.color = new Color(0.6f, 0.65f, 1f);
            moonObj.transform.rotation = Quaternion.Euler(60f, -30f, 0f);

            int w = Level[0].Length;
            int h = Level.Length;

            Box("Floor", new Vector3(0f, -0.5f, 0f), new Vector3(w, 1f, h), floorMat);

            GameObject walls = new GameObject("Walls");
            GameObject shadows = new GameObject("Shadows");
            GameObject flasks = new GameObject("Oil Flasks");
            Vector3 playerPos = Vector3.zero;
            Vector3 exitPos = Vector3.zero;

            for (int y = 0; y < h; y++)
            {
                if (Level[y].Length != w)
                {
                    Debug.LogError("Harita satiri farkli uzunlukta: " + y);
                    return;
                }
                for (int x = 0; x < w; x++)
                {
                    Vector3 cell = CellToWorld(x, y, w, h);
                    switch (Level[y][x])
                    {
                        case '#':
                            Box("Wall", cell + new Vector3(0f, 0.75f, 0f), new Vector3(1f, 1.5f, 1f), wallMat).transform.SetParent(walls.transform);
                            break;
                        case '@':
                            playerPos = cell + new Vector3(0f, 0.45f, 0f);
                            break;
                        case 'X':
                            exitPos = cell + new Vector3(0f, 0.45f, 0f);
                            break;
                        case 'S':
                            MakeShadow(cell + new Vector3(0f, 0.45f, 0f), shadowMat).transform.SetParent(shadows.transform);
                            break;
                        case 'o':
                            MakeFlask(cell + new Vector3(0f, 0.3f, 0f), flaskMat).transform.SetParent(flasks.transform);
                            break;
                    }
                }
            }

            GameObject player = Box("Lantern Bearer", playerPos, Vector3.one * 0.8f, playerMat);
            player.tag = "Player";
            Rigidbody rb = player.AddComponent<Rigidbody>();
            rb.useGravity = false;
            rb.constraints = RigidbodyConstraints.FreezeRotation | RigidbodyConstraints.FreezePositionY;
            rb.interpolation = RigidbodyInterpolation.Interpolate;
            rb.collisionDetectionMode = CollisionDetectionMode.Continuous;

            GameObject lampObj = new GameObject("Lantern Light");
            lampObj.transform.SetParent(player.transform, false);
            lampObj.transform.localPosition = new Vector3(0f, 1.5f, 0f);
            Light lamp = lampObj.AddComponent<Light>();
            lamp.type = LightType.Point;
            lamp.color = new Color(1f, 0.75f, 0.4f);
            lamp.intensity = 3f;
            lamp.range = 8f;

            LanternBearer bearer = player.AddComponent<LanternBearer>();
            SetRef(bearer, "lanternLight", lamp);

            GameObject exit = Box("Exit", exitPos, Vector3.one * 0.9f, exitMat);
            exit.GetComponent<Collider>().isTrigger = true;
            exit.AddComponent<ExitGate>();
            GameObject exitLightObj = new GameObject("Exit Light");
            exitLightObj.transform.SetParent(exit.transform, false);
            exitLightObj.transform.localPosition = new Vector3(0f, 1.5f, 0f);
            Light exitLight = exitLightObj.AddComponent<Light>();
            exitLight.type = LightType.Point;
            exitLight.color = new Color(0.3f, 1f, 0.4f);
            exitLight.intensity = 2f;
            exitLight.range = 3f;

            GameObject camObj = new GameObject("Main Camera");
            camObj.tag = "MainCamera";
            Camera cam = camObj.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Color.black;
            cam.fieldOfView = 50f;
            camObj.AddComponent<AudioListener>();
            camObj.transform.position = playerPos + new Vector3(0f, 16f, 0f);
            camObj.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
            CameraFollow follow = camObj.AddComponent<CameraFollow>();
            SetRef(follow, "target", player.transform);

            GameObject hudObj = new GameObject("HUD");
            GameHUD hud = hudObj.AddComponent<GameHUD>();
            SetRef(hud, "bearer", bearer);

            EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene(), ScenePath);
            AddSceneToBuild(ScenePath);
            Debug.Log("Lantern Tale: sahne kuruldu -> " + ScenePath);
        }

        private static Vector3 CellToWorld(int x, int y, int w, int h)
        {
            
            return new Vector3(x - (w - 1) * 0.5f, 0f, (h - 1) * 0.5f - y);
        }

        private static GameObject Box(string name, Vector3 pos, Vector3 scale, Material mat)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.position = pos;
            go.transform.localScale = scale;
            go.GetComponent<Renderer>().sharedMaterial = mat;
            return go;
        }

        private static GameObject MakeShadow(Vector3 pos, Material mat)
        {
            GameObject s = Box("Shadow", pos, Vector3.one * 0.9f, mat);
            s.GetComponent<Collider>().isTrigger = true;
            Rigidbody rb = s.AddComponent<Rigidbody>();
            rb.isKinematic = true;
            rb.useGravity = false;
            s.AddComponent<Shadow>();
            return s;
        }

        private static GameObject MakeFlask(Vector3 pos, Material mat)
        {
            GameObject f = Box("Oil Flask", pos, Vector3.one * 0.4f, mat);
            BoxCollider col = f.GetComponent<BoxCollider>();
            col.isTrigger = true;
            col.size = Vector3.one * 2f; 
            f.AddComponent<OilFlask>();
            return f;
        }

        private static void SetRef(Object owner, string field, Object value)
        {
            SerializedObject so = new SerializedObject(owner);
            SerializedProperty p = so.FindProperty(field);
            if (p == null)
            {
                Debug.LogError("Alan bulunamadi: " + field);
                return;
            }
            p.objectReferenceValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static Material MakeMaterial(string name, Color color)
        {
            string path = MatFolder + "/" + name + ".mat";
            Material existing = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (existing != null) return existing;

            Shader shader = null;
            if (GraphicsSettings.currentRenderPipeline != null)
            {
                shader = Shader.Find("Universal Render Pipeline/Lit");
            }
            if (shader == null) shader = Shader.Find("Standard");

            Material mat = new Material(shader);
            mat.color = color;
            AssetDatabase.CreateAsset(mat, path);
            return mat;
        }

        private static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            string parent = System.IO.Path.GetDirectoryName(path).Replace('\\', '/');
            string leaf = System.IO.Path.GetFileName(path);
            if (!AssetDatabase.IsValidFolder(parent)) EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, leaf);
        }

        private static void AddSceneToBuild(string path)
        {
            EditorBuildSettingsScene[] scenes = EditorBuildSettings.scenes;
            foreach (EditorBuildSettingsScene s in scenes)
            {
                if (s.path == path) return;
            }
            EditorBuildSettingsScene[] list = new EditorBuildSettingsScene[scenes.Length + 1];
            scenes.CopyTo(list, 0);
            list[scenes.Length] = new EditorBuildSettingsScene(path, true);
            EditorBuildSettings.scenes = list;
        }
    }
}
