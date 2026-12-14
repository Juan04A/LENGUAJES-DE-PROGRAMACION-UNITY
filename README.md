# LDP – Juego de plataformas 2D en Unity
Materia: Lenguajes de Programación | Periodo: 2026-2 | Estado: Completado

Juego de plataformas 2D hecho en **Unity 6** con **C#**. El jugador recorre el nivel recogiendo monedas y diamantes, esquiva trampas, aplasta enemigos y llega a una meta que multiplica el puntaje según la altura a la que se toque. Tiene menú principal, barra de vida con corazones, vidas extra, power-ups, efectos de sonido y pantallas de victoria y de *game over*.

## Capturas / Demo
![Vista principal](docs/screenshots/main.png)

| Menú principal | En juego (HUD con vida, diamantes, monedas y puntaje) |
|---|---|
| ![Menú](docs/screenshots/menu.png) | ![HUD](docs/screenshots/hud.png) |
| **Nivel completado** | **Game Over** |
| ![Victoria](docs/screenshots/victoria.png) | ![Game Over](docs/screenshots/game-over.png) |

## Funcionalidad
- [x] Escena base con sprites, fondos y colliders, y primer script de movimiento del jugador [Commit](https://github.com/Juan04A/LENGUAJES-DE-PROGRAMACION-UNITY/commit/91ca01345dbe410fcea525171b12f06421eb8b18)
- [x] Salto y animaciones del personaje [Commit](https://github.com/Juan04A/LENGUAJES-DE-PROGRAMACION-UNITY/commit/45a0115db393e7c8693dde2dbb55f4dccaaabe5f)
- [x] Prefabs, coleccionables, sistema de vida, trampas, `GameManager`, sonidos y exportación del juego [Commit](https://github.com/Juan04A/LENGUAJES-DE-PROGRAMACION-UNITY/commit/d7ed82c8aa4156c30d47b1bb0689c1a1d07d7781)
- [x] Pulido: enemigos, monedas, diamantes, bloques, pinchos, power-ups, barra de corazones, meta y menú principal [Commit](https://github.com/Juan04A/LENGUAJES-DE-PROGRAMACION-UNITY/commit/e77c686fd64a1d4ec503ed68f1d3f99099d2dcda)
- [x] Versión 1.0: transición entre escenas, zona de caída, resumen final del puntaje y ajustes al movimiento [Commit](https://github.com/Juan04A/LENGUAJES-DE-PROGRAMACION-UNITY/commit/e8d34ee5f7d95d333bd333ec93e914968fe6296c)

## Tecnologías
`C#` | `Unity 6 (6000.6.8f1) · TextMeshPro · URP 2D` | `—` | `Unity Hub`

## Ejecución
Requisitos: [Unity Hub](https://unity.com/download) con el editor **6000.6.8f1**. Unity Hub ofrece instalarlo al abrir el proyecto.

```bash
# Instrucciones paso a paso
git clone https://github.com/Juan04A/LENGUAJES-DE-PROGRAMACION-UNITY.git
```

1. En Unity Hub: **Add → Add project from disk** y selecciona la carpeta clonada.
2. Abre la escena `Assets/Scenes/MenuPrincipal` y presiona **Play ▶**.

**Controles:** `A` / `D` o `←` / `→` para moverse · `Espacio` para saltar (si lo mantienes, saltas más alto) · `Shift izquierdo` para correr.

## Métricas de Progreso
| Indicador | Valor |
|---|---|
| Commits totales | 8 |
| Issues/PRs fusionados | 0/0 |
| Cobertura de pruebas | 0 % (probado de forma manual en el editor) |
| Última actualización | 2026-12-13 |

## Reflexión y Aprendizajes
- **Habilidades desarrolladas:** física 2D (`Rigidbody2D`, colliders y *triggers*), animaciones con `Animator`, prefabs, interfaz con TextMeshPro, audio, cambio de escenas, corrutinas y exportación de un juego.
- **Qué funcionó bien:**
  - **La sensación de control.** El *coyote time* (se puede saltar 0,1 s después de salir de una plataforma), el *jump buffer* (se recuerda el salto presionado justo antes de tocar el suelo), el salto variable y una gravedad mayor al caer hacen que el control se sienta preciso.
  - **Componentes reutilizables.** Scripts pequeños con una sola tarea (`Collectible`, `Trampa`, `Enemigo`, `Diamante`) convertidos en prefabs permitieron armar el nivel arrastrando objetos, sin escribir código nuevo.
  - **IA sencilla pero efectiva.** Los enemigos usan *raycasts* para detectar paredes y bordes y cambian de dirección antes de caerse.
- **Qué se podría mejorar:**
  - Quedaron llamadas a `Debug.Log` y un comentario `// NUEVO` de cuando estaba desarrollando. Se deberían quitar antes de la versión final.
  - `BarraCorazones` recalcula los corazones en cada frame (`Update`). Sería más eficiente actualizarlos solo cuando cambia la vida, con un evento.
  - `Trampa` y `RecompensaVida` llaman a `GetComponent<VidaJugador>()` sin comprobar si existe. Si otro objeto con la etiqueta `Player` los toca, se produce un error.
  - Se usa el *Input Manager* antiguo (`Input.GetAxisRaw`). El nuevo *Input System* facilita soportar mandos y cambiar las teclas.
- **Conceptos clave aplicados de la materia:**
  - **Compilación de C#:** C# se compila a un lenguaje intermedio (IL). Unity lo ejecuta con Mono o lo traduce a C++ con IL2CPP al exportar. Es la misma diferencia entre compilado e interpretado que medí en el Taller 1, llevada a un motor de videojuegos.
  - **Programación orientada a componentes:** cada objeto del juego combina varios componentes (`MonoBehaviour`) en lugar de heredar de una jerarquía grande de clases (composición sobre herencia).
  - **Programación orientada a eventos:** el motor llama a los métodos del script (`Start`, `Update`, `FixedUpdate`, `OnTriggerEnter2D`), y el código reacciona a esos eventos.
  - **Corrutinas:** `IEnumerator` con `yield` permite secuencias que duran varios segundos, como la animación de victoria y el conteo del puntaje, sin congelar el juego.
