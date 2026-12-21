using UnityEngine;
using System.Collections.Generic;
using System.Linq;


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

        IAgent agent;
        bool agentPlays;
        static readonly float[] Speeds = { 4f, 20f, 200f, 5000f }; // pasos por segundo
        int speed;    // índice dentro de Speeds
        float budget; // pasos pendientes de dar

        readonly List<(float reward, int steps, bool success)> history = new();



        bool paused;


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
            agent = new QLearningAgent(env.StateCount, WarehouseEnv.ActionCount);
            history.Clear();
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
            if (agentPlays)
            {
                budget += Speeds[speed] * Time.deltaTime; // pasos que se pueden dar en este fotograma
                for (int i = 0; budget >= 1 && i < 5000; i++)
                {
                    budget -= 1;
                    AgentStep();
                }
            }

            Paint();
        }

        void ManualStep(Move move)
        {
            if (agentPlays || paused) return; // no se puede dar un paso manual mientras juega el agente o está pausado
            if (env.Done) NewEpisode();
            var result = env.Step((int)move);
            episodeReward += result.Reward;
            if (!result.Done) message = "";
            else message = env.Delivered ? $"¡Entregado en {env.Steps} pasos! (el más corto: {optimal})"
                : result.Terminated ? "Has caído en una trampa." : "Se acabaron los pasos.";
        }

        void AgentStep()
        {
            if (paused) return;
            if (env.Done) NewEpisode(); // no se puede dar un paso en un episodio terminado
            
            
            int state = env.State; // 1. Guarda en una variable el estado actual.
            int action = agent.Act(state, explore: true); // 2. Pide al agente una acción para ese estado (explorando).
            var result = env.Step(action); // 3. Aplica la acción al entorno y guarda el resultado.
            episodeReward += result.Reward; // 4. Suma la recompensa del resultado a episodeReward.
            if (result.Done)
            {
                history.Add((episodeReward, env.Steps, env.Delivered));
            }
            agent.Learn(state,action,result);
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

        void ToggleAgent()
        {
            agentPlays = !agentPlays;
            NewEpisode();
        }

        void Pause()
        {
            paused = !paused;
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
            if (GUILayout.Button(agentPlays ? "Juega: AGENTE (M)" : "Juega: TÚ (M)")) ToggleAgent();
            if (GUILayout.Button(paused ? "Reanudar (P)" : "Pausar (P)")) Pause();
            if (GUILayout.Button($"Velocidad: {Speeds[speed]:0.0} pasos/segundo"))
                speed = (speed + 1) % Speeds.Length;


            GUILayout.Space(10);
            GUILayout.Label($"Pasos: {env.Steps}/{env.MaxSteps}");
            GUILayout.Label($"Recompensa del episodio: {episodeReward:0.0}");
            GUILayout.Label($"Camino más corto: {optimal} pasos");
            // TODO estadísticas: episodios, % de éxito y recompensa media del agente.
            var last = history.Skip(Mathf.Max(0, history.Count - 100)).ToList();
            var entregados = last.Count(e => e.success);
            var mediaRecompensa = last.Count > 0 ? last.Average(e => e.reward) : 0f;
            var mediaPasos = last.Count > 0 ? last.Average(e => e.steps) : 0f;
            GUILayout.Label($"Últimos {last.Count} episodios: " +
                $"entregados {entregados} ({100f * entregados / last.Count:0.0}%), " +
                $"recompensa media {mediaRecompensa:0.00}, " +
                $"pasos medios {mediaPasos:0.0}");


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
                case KeyCode.M: ToggleAgent(); break;
                case KeyCode.P: Pause(); break;
                case KeyCode.Plus: speed = Mathf.Min(speed + 1, Speeds.Length - 1); break;
                case KeyCode.Equals: speed = Mathf.Min(speed + 1, Speeds.Length - 1); break;
                case KeyCode.Minus: speed = Mathf.Max(speed - 1, 0); break;
                case KeyCode.KeypadPlus: speed = Mathf.Min(speed + 1, Speeds.Length - 1); break;
                case KeyCode.KeypadMinus: speed = Mathf.Max(speed - 1, 0); break;
                default: return;
            }
            e.Use();
        }
    }
}
