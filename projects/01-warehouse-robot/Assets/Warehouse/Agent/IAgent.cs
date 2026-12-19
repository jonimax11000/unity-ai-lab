namespace Warehouse
{
    /// <summary>Lo único que el juego sabe de tu IA.</summary>
    public interface IAgent
    {
        /// <summary>Elige una acción (0..3). Si explore es false, usa solo lo aprendido.</summary>
        int Act(int state, bool explore);

        /// <summary>Se llama tras cada paso mientras entrena.</summary>
        void Learn(int state, int action, StepResult result);

        /// <summary>Se llama al acabar cada episodio de entrenamiento.</summary>
        void EndEpisode();

        /// <summary>Valor estimado; el juego lo usa para pintar el mapa de calor y las flechas.</summary>
        float Q(int state, int action);
    }
}
