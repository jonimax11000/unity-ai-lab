using System;
using System.Collections.Generic;
using System.Linq;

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

        readonly float epsilon;
        readonly float alpha;

        readonly float gamma;

        readonly float[,] table; // TODO paso 3: tabla Q[state, action]
        readonly Random rng;

        public QLearningAgent(int stateCount, int actionCount, int seed = 0, float epsilon =0.1f,float alpha = 0.1f,float gamma=0.99f)
        {
            this.stateCount = stateCount;
            this.actionCount = actionCount;
            this.epsilon = epsilon;
            this.alpha = alpha;
            this.gamma = gamma;
            rng = new Random(seed);
            // TODO paso 3: crea aquí la tabla Q.
            table = new float[stateCount, actionCount];
        }

        public int Act(int state, bool explore)
        {
            // TODO paso 1: una acción al azar (rng). En el paso 4, epsilon-greedy.
            if(explore && epsilon > rng.NextDouble())
                return rng.Next(actionCount);

            var maxQ = table[state,0];
            List<int> bestActions = new List<int>();
            bestActions.Add(0);

            for(int i = 1; i < actionCount; i++)
            {
                if (maxQ < table[state, i])
                {
                    maxQ = table[state,i];
                    bestActions.Clear();
                    bestActions.Add(i);
                }
                else if (maxQ == table[state, i])
                {
                    bestActions.Add(i);
                }
            }

            return bestActions[rng.Next(bestActions.Count)];
            // TODO paso 4: acción greedy (la mejor según Q).
            
        }

        public void Learn(int state, int action, StepResult result)
        {
            var maxQ = table[result.State,0];
            for (int i = 1;i<actionCount;i++)
            {
                if (maxQ < table[result.State, i])
                {
                    maxQ=table[result.State,i];
                }
            }
            if (result.Terminated)
            {
                maxQ=0;
            }
        
            var objetivo = result.Reward + gamma*maxQ;
            table[state,action] += alpha * (objetivo-table[state,action]);
            // TODO paso 5: actualización de Q-learning.
        }

        public void EndEpisode()
        {
            // TODO paso 7: reduce la exploración.
        }

        public float Q(int state, int action)
        {
            // TODO paso 3: devuelve el valor de la tabla.

            return table[state, action];
        }
    }
}
