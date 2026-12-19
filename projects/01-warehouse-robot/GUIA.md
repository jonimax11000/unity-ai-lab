# Práctica 1: el robot de almacén aprende solo (Q-learning)

## Objetivo

El robot debe aprender, sin que nadie le diga el camino, a recoger el paquete y llevarlo a la zona verde esquivando trampas.

**Lo has conseguido cuando**, en modo **Evaluar** y con 100 episodios:

| Nivel | Éxito | Pasos medios |
|---|---|---|
| 1 a 4 | 100% | 8 / 13 / 18 / 28 |
| 5 (suelo mojado) | lo descubres tú | ¿elige el atajo o el rodeo? ¿por qué? |

## Antes de empezar

1. En Unity Hub, **Add project from disk** y elige `projects/01-warehouse-robot`.
2. Abre la escena `Assets/Warehouse/Warehouse.unity` y pulsa Play.
3. Juega cada nivel con las flechas. **1-5** cambia de nivel y **R** reinicia.

El juego base solo se juega a mano. Conectar el agente, su menú y la visualización es cosa tuya: busca los `TODO`.

## Teoría mínima

- **Estado:** dónde está el robot y si lleva el paquete. **Acción:** arriba, derecha, abajo, izquierda.
- **Recompensa:** paso -0,1; chocar -0,5; trampa -10; recoger +5; entregar +10.
- **Q(s,a):** cuánta recompensa futura esperas si en el estado `s` haces `a` y después juegas bien.

Lecturas, por orden:

1. [Hugging Face Deep RL, unidad 2](https://huggingface.co/learn/deep-rl-course/unit2/introduction): la más práctica. Su página de [Q-learning](https://huggingface.co/learn/deep-rl-course/unit2/q-learning) es la clave.
2. [Sutton y Barto, *Reinforcement Learning*](http://incompleteideas.net/book/the-book-2nd.html), gratis: capítulos 3 y 6 (apartado 6.5).
3. [Curso de David Silver](https://davidstarsilver.wordpress.com/teaching/): lecciones 4 y 5, para profundizar.

## Mapa del código (`Assets/Warehouse/`)

| Archivo | Qué hace | ¿Lo tocas? |
|---|---|---|
| `Agent/QLearningAgent.cs` | Tu IA, vacía | **Sí** |
| `Game/WarehouseGame.cs` | Dibujo, teclado y menú del juego base | **Sí**, en los `TODO` |
| `Agent/IAgent.cs` | Lo que el juego le pide al agente | Léelo |
| `Core/WarehouseEnv.cs` | Reglas: `Reset()` y `Step(acción)` | Léelo |
| `Core/Levels.cs` | Niveles dibujados con texto | En los retos |

`Reset` y `Step` son la misma interfaz que usa [Gymnasium](https://gymnasium.farama.org/environments/toy_text/frozen_lake/), el estándar en Python.

## Pasos

### Paso 1: un agente que se mueve al azar

Haz que `Act` devuelva una acción al azar. En `WarehouseGame`, crea el agente y añade un botón (y la tecla **M**) para elegir quién juega. Cuando juegue el agente, que dé un paso cada cierto tiempo y empiece un episodio nuevo al terminar.

**Comprueba:** el robot se mueve solo y puedes volver a jugar tú. Cambiar de nivel no da errores.

<details><summary>Pista 1</summary>

Un turno es: leer `env.State`, pedir `Act`, llamar a `env.Step`. `ManualStep` hace algo parecido.
</details>

<details><summary>Pista 2</summary>

En `Update`, acumula `Time.deltaTime` y da un paso cuando pase el intervalo.
</details>

### Paso 2: velocidad, pausa y estadísticas

Añade pausa, varias velocidades (hasta miles de pasos por segundo) y muestra episodios, % de éxito de los últimos 100 y recompensa media.

**Comprueba:** anota el % de éxito del azar en cada nivel. Es tu línea base.

<details><summary>Pista 1</summary>

Para ir a miles de pasos por segundo hacen falta varios pasos por fotograma.
</details>

<details><summary>Pista 2</summary>

Pon un tope de pasos por fotograma, o la ventana se congelará.
</details>

### Paso 3: la tabla Q

Crea la tabla (una fila por estado, una columna por acción) y haz que `Q()` la devuelva.

**Comprueba:** compila y el juego sigue igual.

<details><summary>Pista</summary>

El estado ya es un número entre 0 y `stateCount - 1`. ¿Qué estructura de C# permite mirar `[estado, acción]`?
</details>

### Paso 4: elegir acción (epsilon-greedy)

Con probabilidad ε, una acción al azar (explorar). Si no, la de mayor Q (explotar). Si `explore` es `false`, nunca al azar por ε.

**Comprueba:** con la tabla a cero, el robot debe seguir moviéndose en todas direcciones, también con ε = 0.

<details><summary>Pista 1</summary>

¿Qué acción devuelve tu búsqueda del máximo cuando las cuatro valen lo mismo?
</details>

<details><summary>Pista 2</summary>

Los empates se rompen al azar.
</details>

### Paso 5: aprender

Implementa la actualización de Q-learning en `Learn` y llámala desde el juego tras cada paso. Empieza con α = 0,1 y γ = 0,99.

**Comprueba:** en el nivel 1, a velocidad alta, el % de éxito sube claramente.

<details><summary>Pista 1</summary>

Tienes que mover `Q[s,a]` un poco hacia un *objetivo*: lo que has recibido más lo que esperas recibir desde el estado nuevo.
</details>

<details><summary>Pista 2</summary>

`Q[s,a] += α * (objetivo - Q[s,a])`, con `objetivo = r + γ * máximo de Q[s']`.
</details>

<details><summary>Pista 3 (el error más común)</summary>

¿Hay futuro después de entregar o de caer en una trampa? ¿Y si el episodio se corta por límite de pasos? Compara `Terminated` y `Truncated`.
</details>

### Paso 6: ver lo que ha aprendido

Tiñe cada casilla según su mejor valor Q y dibuja una flecha con la mejor acción. Añade una tecla para ocultarlo.

**Comprueba:** el color y las flechas avanzan desde las recompensas hacia atrás.

<details><summary>Pista</summary>

`env.StateOf(x, y, env.Carrying)` da el estado de cualquier casilla. `cam.WorldToScreenPoint` da su posición en pantalla; en `OnGUI` la Y va al revés.
</details>

### Paso 7: explorar menos y evaluar

En `EndEpisode`, reduce ε desde 1 hasta un mínimo pequeño (llámalo al acabar cada episodio). Añade el modo **Evaluar**: sin explorar ni aprender, y con las estadísticas a cero al cambiar de modo. Añade también un botón para olvidar lo aprendido.

**Comprueba:** la tabla de objetivos en los niveles 1 a 4.

<details><summary>Pista</summary>

Multiplicar ε por un número algo menor que 1 en cada episodio funciona bien. No dejes que llegue a cero.
</details>

### Paso 8: exportar y experimentar

Exporta a CSV (episodio, recompensa, pasos, éxito) en la carpeta `results/` del proyecto. Cambia **una cosa cada vez** y haz las gráficas en Python.

1. ε fijo en 0 y ε fijo en 1. ¿Qué pasa y por qué?
2. γ = 0,5 frente a 0,99 en el nivel 4.
3. α = 1 en los niveles 1 y 5. ¿Por qué solo en uno es un problema?

<details><summary>Pista</summary>

`Application.dataPath`, `File.WriteAllText` y `CultureInfo.InvariantCulture`, para que los decimales no salgan con coma.
</details>

## Retos extra

- **SARSA** en un segundo archivo que implemente `IAgent`, y compáralo con Q-learning en el nivel 5.
- Quita la penalización por paso. ¿Sigue encontrando el camino corto?
- Valores iniciales optimistas con ε = 0.
- Diseña un nivel 6 que engañe a tu agente.
- Piensa: ¿cuántos estados habría con 5 paquetes? Esa pregunta lleva al proyecto 4.

## Diario de aprendizaje

Escríbelo aquí: tus resultados, gráficas y lo que te sorprendió. Es la parte que más luce en un portfolio.

---

Cuando termines un paso, pídeme que revise tu código.
