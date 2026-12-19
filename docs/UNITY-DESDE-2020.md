# Unity: qué ha cambiado desde 2020

Unity 2020 pasó a llamar **Unity 6** a la versión 6000.x (tú usas la 6000.3). Lo básico sigue igual: GameObjects, componentes, `MonoBehaviour`, `Awake`, `Update` y `Time.deltaTime`.

| Tema | Antes (2020) | Ahora | Por qué te importa |
|---|---|---|---|
| Entrada | `Input.GetKeyDown(...)` | [Input System](https://docs.unity3d.com/Packages/com.unity.inputsystem@1.19/manual/index.html): `Keyboard.current.spaceKey.wasPressedThisFrame` | En este proyecto está activado **solo el nuevo**: el código antiguo lanza una excepción. |
| Render | Built-in por defecto | URP (aquí, con renderer 2D) | Los shaders y tutoriales antiguos pueden verse en rosa. |
| Interfaz | uGUI (Canvas) | Unity apuesta por **UI Toolkit**; uGUI sigue vigente. [Comparativa](https://docs.unity3d.com/6000.3/Documentation/Manual/UI-system-compare.html) | Aquí usamos `OnGUI` (IMGUI): sirve para paneles de depuración, no para el menú de un juego publicado. |
| Buscar objetos | `FindObjectOfType<T>()` | [`FindAnyObjectByType<T>()`](https://docs.unity3d.com/6000.3/Documentation/ScriptReference/Object.FindAnyObjectByType.html) o `FindFirstObjectByType<T>()` | El antiguo está obsoleto. |
| Física 2D | `rigidbody.velocity` | [`rigidbody.linearVelocity`](https://docs.unity3d.com/6000.3/Documentation/ScriptReference/Rigidbody2D-linearVelocity.html) | Te saldrá en proyectos con físicas. |
| Compilar el juego | Build Settings | [Build Profiles](https://docs.unity3d.com/6000.3/Documentation/Manual/build-profiles.html) | Varias configuraciones guardadas como archivos. |
| C# | C# 8 | [C# 9](https://docs.unity3d.com/6000.3/Documentation/Manual/csharp-compiler.html) | Puedes escribir `new()` sin repetir el tipo. |
| IA en el juego | Barracuda | [Inference Engine](https://docs.unity3d.com/Packages/com.unity.ai.inference@latest) (antes Sentis) | Lo usaremos en el proyecto 3 para ejecutar tu modelo. |

Más detalle en la [guía de actualización oficial](https://docs.unity3d.com/6000.3/Documentation/Manual/UpgradeGuideUnity6.html). Este archivo crecerá con cada proyecto.
