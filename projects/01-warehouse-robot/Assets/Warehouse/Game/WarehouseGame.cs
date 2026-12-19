using UnityEngine;

namespace Warehouse
{
    /// <summary>El juego base: dibuja el almacén y deja jugar con el teclado. El agente lo conectas tú (GUIA.md).</summary>
    public sealed class WarehouseGame : MonoBehaviour
    {
        const float PanelWidth = 260f;

        WarehouseEnv env;
        int level, optimal;
        float episodeReward;
        string message = "";

        SpriteRenderer[,] cells;
        Transform robot, package;
        Sprite square;
        Camera cam;

        void Awake()
        {
            cam = Camera.main;
            cam.orthographic = true;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.10f, 0.11f, 0.13f);
            square = Sprite.Create(Texture2D.whiteTexture, new Rect(0, 0, 4, 4), new Vector2(0.5f, 0.5f), 4);
            Load(0);
        }

        void Load(int index)
        {
            level = index;
            env = new WarehouseEnv(Levels.All[index].Rows, index);
            optimal = env.ShortestPath();

            foreach (Transform child in transform) Destroy(child.gameObject);
            cells = new SpriteRenderer[env.Width, env.Height];
            for (int x = 0; x < env.Width; x++)
                for (int y = 0; y < env.Height; y++)
                    cells[x, y] = Box("Cell", Position(x, y), 0.94f, 0);

            robot = Box("Robot", Position(env.X, env.Y), 0.65f, 2).transform;
            robot.GetComponent<SpriteRenderer>().color = new Color(0.20f, 0.60f, 1f);
            package = Box("Package", Vector3.zero, 0.45f, 3).transform;
            package.GetComponent<SpriteRenderer>().color = new Color(0.75f, 0.50f, 0.25f);

            NewEpisode();
            // TODO agente: al cambiar de nivel cambia el número de estados. ¿Qué hay que recrear?
        }

        SpriteRenderer Box(string name, Vector3 position, float size, int order)
        {
            var go = new GameObject(name);
            go.transform.SetParent(transform, false);
            go.transform.position = position;
            go.transform.localScale = Vector3.one * size;
            var renderer = go.AddComponent<SpriteRenderer>();
            renderer.sprite = square;
            renderer.sortingOrder = order;
            return renderer;
        }

        Vector3 Position(int x, int y) => new(x - (env.Width - 1) / 2f, (env.Height - 1) / 2f - y, 0);

        void NewEpisode()
        {
            env.Reset();
            episodeReward = 0;
            message = "";
        }

        void Update()
        {
            float panel = Mathf.Min(PanelWidth / Screen.width, 0.5f);
            cam.rect = new Rect(panel, 0, 1 - panel, 1);
            cam.orthographicSize = Mathf.Max(env.Height / 2f, env.Width / 2f / cam.aspect) + 0.5f;

            // TODO agente: cuando juegue el agente, aquí avanza sus pasos (velocidad y pausa).
            Paint();
        }

        void ManualStep(Move move)
        {
            if (env.Done) NewEpisode();
            var result = env.Step((int)move);
            episodeReward += result.Reward;
            if (!result.Done) message = "";
            else message = env.Delivered ? $"¡Entregado en {env.Steps} pasos! (el más corto: {optimal})"
                : result.Terminated ? "Has caído en una trampa." : "Se acabaron los pasos.";
        }

        void Paint()
        {
            for (int x = 0; x < env.Width; x++)
                for (int y = 0; y < env.Height; y++)
                {
                    char tile = env.Tile(x, y);
                    // TODO visualización: tiñe cada casilla según el valor que le da tu agente.
                    cells[x, y].color = tile switch
                    {
                        '#' => new Color(0.35f, 0.27f, 0.20f),
                        'X' => new Color(0.75f, 0.20f, 0.20f),
                        'D' => new Color(0.20f, 0.70f, 0.35f),
                        '~' => new Color(0.55f, 0.80f, 0.90f),
                        _ => new Color(0.85f, 0.85f, 0.82f),
                    };
                    if (tile == 'P') package.position = Position(x, y);
                }

            robot.position = Position(env.X, env.Y);
            if (env.Carrying) package.position = robot.position;
            package.gameObject.SetActive(!env.Delivered);
        }

        void OnGUI()
        {
            HandleKey(Event.current);
            // TODO visualización: flechas con la mejor acción de cada casilla.

            GUI.color = new Color(0.16f, 0.17f, 0.20f);
            GUI.DrawTexture(new Rect(0, 0, PanelWidth, Screen.height), Texture2D.whiteTexture);
            GUI.color = Color.white;
            GUILayout.BeginArea(new Rect(10, 10, PanelWidth - 20, Screen.height - 20));

            GUILayout.Label($"Nivel {level + 1}: {Levels.All[level].Name}");
            GUILayout.BeginHorizontal();
            for (int i = 0; i < Levels.All.Length; i++)
                if (GUILayout.Button((i + 1).ToString())) Load(i);
            GUILayout.EndHorizontal();

            // TODO menú del agente: quién juega, pausa, velocidad, entrenar/evaluar, olvidar, exportar.

            GUILayout.Space(10);
            GUILayout.Label($"Pasos: {env.Steps}/{env.MaxSteps}");
            GUILayout.Label($"Recompensa del episodio: {episodeReward:0.0}");
            GUILayout.Label($"Camino más corto: {optimal} pasos");
            // TODO estadísticas: episodios, % de éxito y recompensa media del agente.

            GUILayout.Space(10);
            GUILayout.Label("Flechas o WASD. R reinicia. 1-5 cambia de nivel.");
            GUILayout.Label(message);
            GUILayout.EndArea();
        }

        void HandleKey(Event e)
        {
            if (e.type != EventType.KeyDown) return;
            if (e.keyCode >= KeyCode.Alpha1 && e.keyCode < KeyCode.Alpha1 + Levels.All.Length)
                Load(e.keyCode - KeyCode.Alpha1);

            switch (e.keyCode)
            {
                case KeyCode.UpArrow: case KeyCode.W: ManualStep(Move.Up); break;
                case KeyCode.RightArrow: case KeyCode.D: ManualStep(Move.Right); break;
                case KeyCode.DownArrow: case KeyCode.S: ManualStep(Move.Down); break;
                case KeyCode.LeftArrow: case KeyCode.A: ManualStep(Move.Left); break;
                case KeyCode.R: NewEpisode(); break;
                // TODO agente: atajos de teclado de tu menú.
                default: return;
            }
            e.Use();
        }
    }
}
