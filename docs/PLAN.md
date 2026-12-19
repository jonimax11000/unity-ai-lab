# Plan del curso

## Cómo son las clases

En cada proyecto se entrega el **juego base**, jugable a mano, con sus niveles. Todo lo del agente lo construyes tú a partir de los `TODO`: la IA, conectarla al juego, su menú y la visualización.

Cada `projects/NN-nombre/GUIA.md` tiene:

1. **Objetivo:** qué vas a aprender y cómo sabrás que funciona (métrica concreta).
2. **Teoría mínima:** los conceptos necesarios, con enlaces.
3. **Mapa del código:** qué piezas tiene el juego y dónde se conecta la IA.
4. **Pasos:** de uno en uno y muy guiados al principio, cada uno con su **porqué** (de IA, de C# y de Unity) y comprobable antes de seguir. Lo nuevo de Unity se recoge en [UNITY-DESDE-2020.md](UNITY-DESDE-2020.md).
5. **Pistas graduadas:** plegadas, de menos a más explícitas. **Sin solución**, salvo que la pidas.
6. **Retos extra** y **diario de aprendizaje** (tus resultados y gráficas, que sirven para el portfolio).

Al terminar un paso, pides revisión y se comenta tu código.

## Ruta (de básico a avanzado)

| Nº | Proyecto | Qué aprendes | IA con |
|----|----------|--------------|--------|
| 1 | **Robot de almacén:** rejilla 2D con estanterías, trampas y entregas | Aprendizaje por refuerzo: estados, recompensas, Q-learning | C# desde cero |
| 2 | **Circuito evolutivo:** coches 2D con sensores en pistas cada vez más difíciles | Red neuronal a mano y algoritmo genético | C# desde cero |
| 3 | **Planta de reciclaje:** clasificar objetos en una cinta mediante cámara | Datos, entrenamiento supervisado, MLP y CNN, exportar a ONNX | PyTorch + Unity Inference Engine |
| 4 | **Dron de rescate:** volar entre obstáculos hasta un objetivo | DQN propio, comunicación Unity y Python | PyTorch |
| 5 | **Plataformas 3D:** niveles con saltos, llaves y enemigos, personaje original | PPO, curriculum learning, generalización | ML-Agents |
| 6 | **Deporte de arena 2 contra 2** | Multiagente y self-play | ML-Agents |

El orden y los temas pueden cambiar. Ideas para después: aprendizaje por imitación (sirve cuando la recompensa es difícil de definir), NPCs con LLM, generación procedural de niveles, VR.

## Repositorio

- `development`: rama de trabajo.
- `main`: todos los proyectos terminados y el índice.
- `project/NN-nombre`: un solo proyecto, creada al terminarlo.
- Cada proyecto es un proyecto de Unity independiente en `projects/NN-nombre/`.
- Assets externos solo con licencia libre (por ejemplo, [Kenney](https://kenney.nl/assets), CC0), citados en el README del proyecto.
