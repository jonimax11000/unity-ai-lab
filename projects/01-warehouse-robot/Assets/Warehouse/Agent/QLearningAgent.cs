using System;

namespace Warehouse
{
    /// <summary>
    /// TU TRABAJO. Está vacío y todavía no está conectado al juego.
    /// Sigue GUIA.md, paso a paso.
    /// </summary>
    public sealed class QLearningAgent : IAgent
    {
        readonly int stateCount;
        readonly int actionCount;
        readonly Random rng;

        public QLearningAgent(int stateCount, int actionCount, int seed = 0)
        {
            this.stateCount = stateCount;
            this.actionCount = actionCount;
            rng = new Random(seed);
            // TODO paso 3: crea aquí la tabla Q.
        }

        public int Act(int state, bool explore)
        {
            // TODO paso 1: una acción al azar (rng). En el paso 4, epsilon-greedy.
            return rng.Next(actionCount);
        }

        public void Learn(int state, int action, StepResult result)
        {
            // TODO paso 5: actualización de Q-learning.
        }

        public void EndEpisode()
        {
            // TODO paso 7: reduce la exploración.
        }

        public float Q(int state, int action)
        {
            // TODO paso 3: devuelve el valor de la tabla.
            return 0f;
        }
    }
}
