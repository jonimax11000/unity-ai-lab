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

### Cómo funciona el juego (léelo antes, 2 minutos)

Abre `Game/WarehouseGame.cs`. Unity llama solo a estos métodos:

| Método | Cuándo | Para qué lo usa este juego |
|---|---|---|
| `Awake()` | Una vez, al arrancar | Preparar la cámara y cargar el nivel 1 |
| `Update()` | Cada fotograma | Ajustar la cámara y pintar |
| `OnGUI()` | Varias veces por fotograma | Menú y teclado |

Las reglas están en `env`: `env.State` es un número que describe la situación, `env.Step(acción)` mueve el robot y devuelve un `StepResult`, y `env.Reset()` empieza de nuevo. Fíjate en `ManualStep`: **el agente hace lo mismo que tú**, solo que la acción no viene del teclado.

**Por qué**

- **Reglas separadas del dibujo:** `WarehouseEnv` no sabe nada de Unity. Así se puede probar sin abrir una escena y entrenar miles de pasos sin dibujar cada uno.
- **Objetos creados por código:** los niveles son texto, así que `Load` fabrica las casillas en vez de colocarlas a mano en la escena.
- **Teclado con `Event.current`:** en tu proyecto `Input.GetKeyDown` ya no funciona. Los cambios desde 2020 están en [UNITY-DESDE-2020.md](../../docs/UNITY-DESDE-2020.md).

Después de cada cambio, guarda, vuelve a Unity, espera a que compile y mira que la **Console** no tenga errores rojos.

### Paso 1: un agente que se mueve al azar

#### 1.1 Que el agente elija al azar

En `Agent/QLearningAgent.cs`, método `Act`, sustituye `return 0;` para devolver un número al azar entre 0 y `actionCount - 1`. Ya tienes un generador creado: `rng`.

<details><summary>Pista</summary>

`System.Random` tiene un método `Next(máximo)` que devuelve un entero de 0 a máximo - 1.
</details>

**Por qué**

- Un agente al azar es tu **línea base**: sin ella no puedes saber si el entrenado ha aprendido algo.
- `System.Random` con semilla repite la misma secuencia, así que puedes reproducir un fallo. `UnityEngine.Random` es global y cualquier otro script altera su secuencia.

#### 1.2 Crear el agente en el juego

En `WarehouseGame`, junto a los otros campos (`WarehouseEnv env;`...), añade:

```csharp
IAgent agent;
bool agentPlays;
float timer;
const float StepInterval = 0.25f; // segundos entre pasos del agente
```

En `Load`, donde está el `TODO agente`, crea un `QLearningAgent` y guárdalo en `agent`. Mira su constructor: pide el número de estados y de acciones.

<details><summary>Pista</summary>

El entorno sabe cuántos estados tiene (`env.StateCount`). El número de acciones es una constante de `WarehouseEnv`.
</details>

**Por qué**

- El campo es de tipo `IAgent`, la interfaz: el juego no depende de *cómo* aprende el agente y luego puedes cambiarlo por SARSA sin tocar el juego.
- Se crea en `Load` porque cada nivel tiene un número distinto de estados.

#### 1.3 Un turno del agente

Añade este método debajo de `ManualStep` y rellena los cuatro comentarios, una línea cada uno:

```csharp
void AgentStep()
{
    if (env.Done) NewEpisode(); // no se puede dar un paso en un episodio terminado

    // 1. Guarda en una variable el estado actual.
    // 2. Pide al agente una acción para ese estado (explorando).
    // 3. Aplica la acción al entorno y guarda el resultado.
    // 4. Suma la recompensa del resultado a episodeReward.
}
```

**Por qué**

- Es el bucle de todo aprendizaje por refuerzo: **observar, decidir, actuar, recibir recompensa**.
- El agente solo recibe un número de estado. No ve el mapa ni conoce las reglas: las descubre probando.
- El estado se guarda **antes** de `Step` porque en el paso 5 necesitarás saber desde dónde actuaste.

#### 1.4 Llamarlo cada cierto tiempo

`Update` se ejecuta unas 60 veces por segundo o más: demasiado para verlo. Se acumula el tiempo y se actúa cuando pasa el intervalo. En el `TODO agente` de `Update`:

```csharp
if (agentPlays)
{
    timer += Time.deltaTime; // segundos desde el fotograma anterior
    if (timer >= StepInterval)
    {
        timer -= StepInterval;
        AgentStep();
    }
}
```

**Por qué**

- Contar `deltaTime` hace que la velocidad sea la misma en un PC rápido y en uno lento.
- Se resta el intervalo en vez de poner `timer = 0` para no perder el tiempo sobrante.
- Unity 6 ofrece además `Awaitable` para esperar sin `Update`, pero aquí `Update` facilita la pausa y la velocidad.

#### 1.5 El botón y la tecla M

1. Escribe un método `ToggleAgent()` que invierta `agentPlays` (operador `!`) y empiece un episodio nuevo.
2. En `OnGUI`, en el `TODO menú del agente`, añade el botón. `GUILayout.Button` lo dibuja y devuelve `true` el momento en que lo pulsas:

```csharp
if (GUILayout.Button(agentPlays ? "Juega: AGENTE (M)" : "Juega: TÚ (M)")) ToggleAgent();
```

3. En `HandleKey`, en el `TODO agente`, añade un `case` para `KeyCode.M`. Copia la forma del de `KeyCode.R`.
4. Haz que las flechas y WASD **no** muevan el robot cuando juega el agente.

<details><summary>Pista para el punto 4</summary>

Un `if` delante de cada `ManualStep`, o uno solo al principio de `ManualStep` que haga `return`.
</details>

**Por qué**

- `OnGUI` es interfaz *inmediata*: no existe ningún objeto botón; se dibuja de nuevo cada vez y la llamada te dice si lo han pulsado.
- Si tú y el agente movéis a la vez, los episodios se mezclan y las estadísticas dejan de significar nada.

**Comprueba el paso 1:**

- [ ] Con **M** el robot se mueve solo, unas 4 veces por segundo.
- [ ] Con **M** otra vez vuelves a jugar tú.
- [ ] Cambias de nivel con el agente jugando y no hay errores.

| Si pasa esto | Revisa |
|---|---|
| El robot siempre va hacia arriba | 1.1 |
| `NullReferenceException` | 1.2: el agente no se ha creado |
| No se mueve | ¿`agentPlays` cambia? ¿Está el código de 1.4? |

### Paso 2: pausa, velocidad y estadísticas

#### 2.1 Pausa

Igual que en 1.5: un campo `bool paused`, un botón, la tecla `KeyCode.Space` y una condición más en el `if` de `Update`.

**Comprueba:** la pausa congela al agente y al quitarla continúa.

**Por qué**

- Un campo propio detiene solo al agente. `Time.timeScale = 0` detendría todo lo que dependa del tiempo en el juego.

#### 2.2 Velocidad

Con un paso por intervalo nunca pasarás de un paso por fotograma, y para entrenar hacen falta miles por segundo. Cambia `timer` y `StepInterval` por:

```csharp
static readonly float[] Speeds = { 4f, 20f, 200f, 5000f }; // pasos por segundo
int speed;    // índice dentro de Speeds
float budget; // pasos pendientes de dar
```

En `Update`, la idea es:

1. Sumar a `budget` los pasos que tocan en este fotograma: velocidad × `Time.deltaTime`.
2. Mientras `budget` sea al menos 1, restar 1 y llamar a `AgentStep()`.
3. Poner un tope (por ejemplo, 5000 pasos por fotograma) para que la ventana no se congele.

<details><summary>Pista</summary>

Un `for` puede tener dos condiciones: `for (int i = 0; budget >= 1 && i < 5000; i++)`.
</details>

Después, haz que las teclas `KeyCode.Plus` / `Equals` / `KeypadPlus` y `Minus` / `KeypadMinus` cambien `speed`, sin salirse del array (`Mathf.Min` y `Mathf.Max`). Muestra la velocidad actual en el menú.

> **¿Por qué `Equals`?** Windows identifica la tecla `+` del teclado principal con el mismo código que la tecla `=+` del teclado estadounidense, y Unity la llama `KeyCode.Equals`. Sin ese caso, en un teclado español solo funcionaría el `+` del teclado numérico.

**Comprueba:** a máxima velocidad el robot parece teletransportarse.

**Por qué**

- Separar **pasos de simulación** de **fotogramas** es una idea central al entrenar: se calcula mucho y se dibuja poco.
- El tope evita un círculo vicioso: un fotograma lento hace crecer `deltaTime`, que pide más pasos, que lo hacen aún más lento. Por lo mismo conviene limitarlo con `Mathf.Min(Time.deltaTime, 0.05f)`.

#### 2.3 Guardar cada episodio

Arriba del archivo:

```csharp
using System.Collections.Generic;
using System.Linq;
```

Un campo para el historial:

```csharp
readonly List<(float reward, int steps, bool success)> history = new();
```

- Al final de `AgentStep`, si el resultado ha terminado el episodio (`Done`), añade a `history` la recompensa, los pasos y si se entregó.
- En `Load`, vacía el historial: son estadísticas de otro nivel.

<details><summary>Pista</summary>

`history.Add((a, b, c));` con doble paréntesis. Los pasos y la entrega los sabe `env`.
</details>

**Por qué**

- `readonly` impide cambiar la lista por otra, pero no añadir o vaciar elementos.
- `new()` sin repetir el tipo es de C# 9, posterior a la versión que usaste.

#### 2.4 Mostrarlas

En el `TODO estadísticas` de `OnGUI`, muestra con `GUILayout.Label` los episodios jugados y, de los últimos 100, el % de éxito y la recompensa media.

```csharp
var last = history.Skip(Mathf.Max(0, history.Count - 100)).ToList();
```

A partir de `last`: `Count(h => h.success)` cuenta los éxitos y `Average(h => h.reward)` hace la media.

<details><summary>Pista</summary>

`Average` de una lista vacía da error: comprueba antes `last.Count > 0`. Para el porcentaje usa `100f`, o la división entre enteros dará 0.
</details>

**Por qué**

- El aprendizaje por refuerzo es ruidoso: un episodio suelto no dice nada, la media de 100 sí muestra la tendencia.
- LINQ crea objetos en memoria en cada llamada. En un panel no importa; en lógica que corre miles de veces por segundo, evítalo.

**Comprueba el paso 2:** pon la velocidad máxima, espera a tener más de 100 episodios en cada nivel y anota aquí el % de éxito del azar. Es tu línea base.

| Nivel | 1 | 2 | 3 | 4 | 5 |
|---|---|---|---|---|---|
| Éxito al azar | | | | | |

### Paso 3: la tabla Q

Crea la tabla (una fila por estado, una columna por acción) y haz que `Q()` la devuelva.

**Por qué**

- Hay pocos estados (el nivel 4 tiene 240, unos 960 valores), así que cabe todo en una tabla. Cuando no quepa, hará falta una red neuronal (proyecto 4).
- Se guarda el valor de cada **acción**, no solo de cada casilla, para poder elegir sin conocer las reglas.

**Comprueba:** compila y el juego sigue igual.

<details><summary>Pista</summary>

El estado ya es un número entre 0 y `stateCount - 1`. ¿Qué estructura de C# permite mirar `[estado, acción]`?
</details>

### Paso 4: elegir acción (epsilon-greedy)

Con probabilidad ε, una acción al azar (explorar). Si no, la de mayor Q (explotar). Si `explore` es `false`, nunca al azar por ε.

**Por qué**

- Si solo explotas, repites lo primero que funcionó y puede haber algo mejor. Si solo exploras, nunca usas lo aprendido.

**Comprueba:** con la tabla a cero, el robot debe seguir moviéndose en todas direcciones, también con ε = 0.

<details><summary>Pista 1</summary>

¿Qué acción devuelve tu búsqueda del máximo cuando las cuatro valen lo mismo?
</details>

<details><summary>Pista 2</summary>

Los empates se rompen al azar.
</details>

### Paso 5: aprender

Implementa la actualización de Q-learning en `Learn` y llámala desde el juego tras cada paso. Empieza con α = 0,1 y γ = 0,99.

**Por qué**

- No espera al final del episodio: corrige su estimación usando la estimación del estado siguiente. Así la recompensa se propaga hacia atrás, casilla a casilla.
- Usa el **máximo** del estado siguiente aunque luego explore: aprende la política buena mientras se comporta de otra forma.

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

**Por qué**

- En IA los errores no suelen dar excepciones: el agente simplemente aprende mal. Ver los valores es tu depurador.
- En `OnGUI` la Y crece hacia abajo y en el mundo crece hacia arriba, por eso hay que invertirla.

**Comprueba:** el color y las flechas avanzan desde las recompensas hacia atrás.

<details><summary>Pista</summary>

`env.StateOf(x, y, env.Carrying)` da el estado de cualquier casilla. `cam.WorldToScreenPoint` da su posición en pantalla; en `OnGUI` la Y va al revés.
</details>

### Paso 7: explorar menos y evaluar

En `EndEpisode`, reduce ε desde 1 hasta un mínimo pequeño (llámalo al acabar cada episodio). Añade el modo **Evaluar**: sin explorar ni aprender, y con las estadísticas a cero al cambiar de modo. Añade también un botón para olvidar lo aprendido.

**Por qué**

- Al principio no sabe nada y conviene probar; al final conviene usar lo que sabe.
- Mientras entrena sigue fallando a propósito por ε. **Evaluar** mide lo aprendido sin ese ruido.

**Comprueba:** la tabla de objetivos en los niveles 1 a 4.

<details><summary>Pista</summary>

Multiplicar ε por un número algo menor que 1 en cada episodio funciona bien. No dejes que llegue a cero.
</details>

### Paso 8: exportar y experimentar

Exporta a CSV (episodio, recompensa, pasos, éxito) en la carpeta `results/` del proyecto. Cambia **una cosa cada vez** y haz las gráficas en Python.

1. ε fijo en 0 y ε fijo en 1. ¿Qué pasa y por qué?
2. γ = 0,5 frente a 0,99 en el nivel 4.
3. α = 1 en los niveles 1 y 5. ¿Por qué solo en uno es un problema?
4. En el nivel 5, ¿el agente pisa alguna vez el suelo mojado? Calcula a mano cuánto vale el atajo (pasos que ahorra frente a la probabilidad de caer en una trampa) y cambia `SlipChance` o `TrapReward` hasta que el agente cambie de opinión. ¿Dónde está el punto de equilibrio?

**Por qué**

- Si cambias dos cosas a la vez, no sabes cuál causó el efecto.
- Windows en español escribe los decimales con coma, que en un CSV separa columnas.
- `results/` va fuera de `Assets` para que Unity no intente importarlo. En un juego compilado se usaría `Application.persistentDataPath`.

<details><summary>Pista</summary>

`Application.dataPath`, `File.WriteAllText` y `CultureInfo.InvariantCulture`, para que los decimales no salgan con coma.
</details>

## Fase opcional: muchos almacenes a la vez

Hazla después del paso 7. Vas a entrenar **un solo agente** con 20 almacenes (o más) jugando a la vez, como en los vídeos de entrenamiento.

```
            ┌── almacén 1 ──┐
 agente ────┼── almacén 2 ──┼──> todos escriben en la MISMA tabla Q
 (una Q)    └── almacén N ──┘
```

**Por qué**

- En cada turno recoges N experiencias en vez de una, desde sitios distintos del mapa. Es lo que se llama *entornos vectorizados*.
- **Ojo con lo que se gana:** todo corre en un solo hilo, así que a velocidad máxima no harás muchos más pasos por segundo. Ganas experiencia por turno y puedes verlo. La aceleración real aparece cuando simular cuesta mucho, o repartiendo el trabajo entre núcleos (F5).

### F1: separar "un almacén" del resto

Ahora `WarehouseGame` mezcla un almacén con el menú y el teclado. Crea `Game/WarehouseView.cs`, una clase normal (sin `MonoBehaviour`) que represente **un** almacén:

```csharp
public sealed class WarehouseView
{
    public readonly WarehouseEnv Env;
    readonly Transform root; // padre de sus casillas, su robot y su paquete

    public WarehouseView(/* padre, filas, semilla, posición, sprite */) { }
    public void Paint() { }
}
```

Mueve ahí lo que hacen `Load`, `Box`, `Position` y `Paint` para un almacén. Deja `WarehouseGame` con **una** vista y no sigas hasta que todo funcione como antes.

**Por qué:** primero se reorganiza sin cambiar el comportamiento, y luego se amplía. Si haces las dos cosas a la vez, no sabrás cuál rompió algo.

<details><summary>Pista</summary>

`Box` usa `transform.position`, que es la posición en el mundo. Para que las casillas se muevan con su padre necesitas `localPosition`.
</details>

### F2: N almacenes

- Cambia la vista única por un array o una lista. El número de robots se elige en el menú: **1, 4, 20 o 100** (empieza probando con 4). Cambiarlo reinicia el entrenamiento, para que las comparaciones sean justas.
- Da a cada entorno una **semilla distinta**.
- Coloca las vistas en rejilla: `columnas = Mathf.CeilToInt(Mathf.Sqrt(n))`, y desplaza cada una según su columna y su fila, dejando un hueco.
- Ajusta `orthographicSize` para que quepan todas.

**Por qué:** con la misma semilla, los almacenes mojados resbalarían igual y estarías repitiendo la misma experiencia.

<details><summary>Pista</summary>

Columna = `i % columnas`; fila = `i / columnas`.
</details>

**Comprueba:** ves N almacenes y ninguno se solapa. Jugando a mano solo se mueve el primero.

### F3: un turno para todos

Haz que `AgentStep` reciba una vista, y que cada turno recorra todas. El agente es **el mismo** para todas.

**Por qué:** `QLearningAgent` no necesita cambios, porque solo ve estados y acciones; no sabe de qué almacén vienen.

**Piensa antes de ejecutar:** `EndEpisode` se llama ahora N veces más a menudo. ¿Qué le pasa a ε? ¿Cómo lo compensarías?

<details><summary>Pista</summary>

ε baja por episodio. Puedes usar un factor de reducción más cercano a 1, o calcular ε según el total de pasos.
</details>

**Rendimiento:** pinta el mapa de calor y las flechas solo en el primer almacén, o en ninguno cuando N sea grande.

### F4: medir si sirve

Añade al menú el total de pasos y el tiempo de entrenamiento (`System.Diagnostics.Stopwatch`). Compara N = 1, 20 y 100 en el nivel 4, hasta llegar al 95% de éxito:

| N | Turnos | Pasos totales | Segundos |
|---|---|---|---|
| 1 | | | |
| 20 | | | |
| 100 | | | |

Escribe tu conclusión: ¿qué mejora y qué no? Prueba también a no dibujar mientras entrena.

### F6: comparativas y sobreentrenamiento

Exporta un CSV por prueba, con el número de robots en el nombre, y dibuja todas las curvas en una gráfica de Python: **% de éxito frente a pasos totales** (no frente a turnos).

**Por qué:** con los pasos totales se compara la misma cantidad de experiencia. Con turnos, 100 robots parecen mucho mejores solo porque han practicado 100 veces más.

1. **¿Cuándo deja de mejorar?** Marca en cada curva dónde se aplana. Todo lo que entrenas después, ¿sirve de algo?
2. **¿Más robots es sobreentrenar?** Compara la tabla final con 1 y con 100 robots usando la misma cantidad de pasos.
3. **Memorizar frente a generalizar:** entrena en el nivel 3. Copia ese nivel en `Levels.cs`, mueve solo el paquete o dos trampas, y **evalúa en la copia sin olvidar lo aprendido**. ¿Qué pasa?

Aquí el "sobreentrenamiento" no se parece del todo al de clasificar imágenes: con un mapa fijo, entrenar de más no suele empeorar el resultado, solo desperdicia tiempo. El problema está en la prueba 3: la tabla **memoriza ese mapa** y no sabe nada de otro. En el proyecto 3 verás el sobreajuste clásico, con datos de entrenamiento y de validación.

<details><summary>Pista para la prueba 3</summary>

Cargar un nivel olvida lo aprendido. Necesitas una opción para conservar el agente al cambiar entre dos niveles del **mismo tamaño**.
</details>

### F5: reto avanzado, varios núcleos

Prueba a ejecutar los entornos con `Parallel.For`. Antes, responde:

1. ¿Puedes tocar un `Transform` desde otro hilo?
2. ¿Qué pasa si dos hilos escriben la misma celda de la tabla?
3. ¿Se puede compartir un `System.Random` entre hilos?

<details><summary>Pista</summary>

La API de Unity solo se usa desde el hilo principal: calcula en paralelo y pinta después. `System.Random` no es seguro entre hilos.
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
