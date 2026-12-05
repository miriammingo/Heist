# HEIST

**Un juego 2D de sigilo en el que cada robo pone a prueba tu estrategia y el museo aprende de tus movimientos.**

En **HEIST**, te conviertes en un ladrón que se infiltra en un museo para hacerse con tres tesoros: un diamante, una corona y un cáliz. Tu misión parece sencilla: recogerlos y alcanzar la salida sin que te capturen. Pero el museo está vigilado por guardias capaces de patrullar, investigar movimientos sospechosos, perseguirte y buscarte cuando desapareces de su campo de visión.

Cuantos más tesoros consigues, más se refuerza la seguridad. Y si te atrapan, el museo recuerda las salas que has frecuentado para adaptar la vigilancia en el siguiente intento. **Tienes cinco intentos para completar el golpe.**

## Cómo se juega

1. **Explora el museo** y observa las rutas de los guardias y sus conos de visión.
2. **Acércate a los tesoros** y pulsa `E` para recogerlos.
3. **Evita que te descubran.** Utiliza las paredes para romper la línea de visión y cambia de ruta cuando los guardias te persigan.
4. **Escapa con los tres tesoros.** Cuando tengas el diamante, la corona y el cáliz, llega a la salida y pulsa `E`.

Si un guardia te captura, pierdes todos los tesoros de ese intento. Puedes volver a intentarlo, pero el museo conservará la información sobre tus recorridos. Tras cinco intentos fallidos, el golpe termina.

## Mecánicas principales

### Guardias con inteligencia artificial

Cada guardia cuenta con dos zonas de visión y puede reaccionar de distintas formas según la posición del ladrón. Su comportamiento se organiza en cuatro estados:

- **Patrol:** sigue una ruta de vigilancia.
- **Investigate:** se acerca a comprobar una presencia sospechosa.
- **Chase:** persigue al ladrón cuando lo detecta claramente.
- **Search:** examina la zona donde lo vio por última vez antes de volver a patrullar.

Las paredes bloquean la visión. Para desplazarse por el museo y rodear obstáculos, los guardias utilizan el algoritmo de búsqueda de caminos **A\***.

### Seguridad progresiva

| Tesoros recogidos | Respuesta del museo |
|---|---|
| **0 / 3** | Dos guardias patrullan el museo. |
| **1 / 3** | Se incorpora un tercer guardia. |
| **2 / 3** | Se incorpora un cuarto guardia. |
| **3 / 3** | Se activa **HIGH ALERT**: toca llegar a la salida. |

Los refuerzos aparecen en posiciones alejadas del jugador para evitar capturas injustas.

### Un museo con memoria

El juego registra las salas visitadas, las entradas a cada una y el tiempo que el ladrón pasa en ellas. Estos datos se conservan **entre intentos de un mismo golpe** y permiten adaptar las zonas vigiladas por los refuerzos.

Al comenzar un golpe nuevo, se reinician tanto los intentos como la memoria del museo.

### Intentos y pausa

Cada golpe dispone de un máximo de **cinco intentos**. El menú de pausa permite reanudar el juego, reiniciar voluntariamente el intento (consumiendo una oportunidad) o abandonar el golpe y empezar uno nuevo.

## Controles

| Tecla | Acción |
|---|---|
| `W` `A` `S` `D` / flechas | Moverse en ocho direcciones; combinar dos teclas permite moverse en diagonal. |
| `E` | Recoger tesoros e interactuar con la salida. |
| `ESC` | Abrir o cerrar el menú de pausa. |

## 🛠️ Tecnologías y arquitectura

- **Motor:** Unity 6 (`6000.6.8f1`)
- **Lenguaje:** C#
- **Paradigma:** programación orientada a objetos
- **Control de versiones:** Git y GitHub

La arquitectura separa las responsabilidades del jugador, los guardias, la navegación, la seguridad, la interfaz y la gestión de la partida. Entre los patrones y técnicas empleados destacan:

| Patrón o técnica | Aplicación |
|---|---|
| **State** | Gestionar los estados de comportamiento de los guardias. |
| **Observer** | Notificar la recogida de tesoros y la captura del ladrón mediante eventos. |
| **Singleton** | Mantener una única instancia de `HeistSessionManager` entre recargas de escena. |
| **A\*** | Calcular rutas que eviten los obstáculos del museo. |

## Ejecutar el proyecto

1. Clona el repositorio:

   ```bash
   git clone https://github.com/miriammingo/Heist.git
   ```

2. Abre la carpeta del proyecto desde **Unity Hub** con la versión **Unity 6000.6.8f1**.
3. Abre la escena **`Museum`** y pulsa **Play** en el editor.

## Documentación

La carpeta [`Docs/`](Docs/) contiene el documento de diseño de arquitectura, las historias de usuario, los requisitos del proyecto y los diagramas UML.

## Autoras

- **Miriam Mingo Revuelta**
- **Ángela Porres Cobb**

**Universidad Pontificia Comillas – ICAI**  
Grado en Ingeniería Matemática e Inteligencia Artificial · Curso 2026–2027
