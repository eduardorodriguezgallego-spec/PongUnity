# Pong Unity

Juego Pong desarrollado en Unity 2D usando C#.

## Descripción

El proyecto consiste en una versión del juego clásico Pong para dos jugadores.

Cada jugador controla una raqueta y debe evitar que la pelota atraviese su zona de fondo. Cuando la pelota toca la pared de fondo de un jugador, el rival consigue un punto.

La partida termina cuando uno de los jugadores alcanza 3 puntos.

## Versión de Unity

- Unity 6000.4.2f1 LTS

## Controles

Jugador izquierdo:

- W: mover raqueta hacia arriba
- S: mover raqueta hacia abajo

Jugador derecho:

- Flecha arriba: mover raqueta hacia arriba
- Flecha abajo: mover raqueta hacia abajo

Otros controles:

- ESPACIO: iniciar la pelota después de comenzar la partida o después de un gol
- R: reiniciar la partida cuando hay ganador

## Funcionalidades principales

- Campo de juego estilo Pong clásico.
- Dos jugadores.
- Movimiento vertical de raquetas.
- Pelota con movimiento automático.
- Rebote en paredes superior e inferior.
- Rebote contra las raquetas.
- Detección de goles.
- Marcador visible en pantalla.
- Final de partida al llegar a 3 puntos.
- Mensaje indicando el jugador ganador.
- Sonido al golpear la pelota con una raqueta.
- Sonido al marcar un gol.

## Mejoras añadidas

- Interfaz visual inspirada en el Pong clásico.
- Línea central discontinua.
- Bordes visuales del campo.
- Mensaje inicial: “Pulsa ESPACIO para empezar”.
- La pelota vuelve al centro tras cada gol.
- La pelota espera a que el jugador pulse ESPACIO para reanudarse.
- Reinicio de partida con la tecla R.
- Rebote dinámico de la pelota según la zona de impacto con la raqueta.
- Aumento progresivo de velocidad de la pelota tras golpear las raquetas.

## Scripts principales

### PaddleMovement.cs

Controla el movimiento vertical de cada raqueta mediante teclas asignadas.

### BallMovement.cs

Controla el movimiento inicial de la pelota, su reinicio y el lanzamiento después de pulsar ESPACIO.

### BallCollision.cs

Gestiona el rebote contra las raquetas, el sonido de golpeo y el aumento de velocidad.

### GoalZone.cs

Detecta cuándo la pelota entra en una zona de gol y actualiza el marcador.

### GameManager.cs

Controla el marcador, la condición de victoria y el reinicio de la partida.

### SoundManager.cs

Gestiona los sonidos del juego.

## Estructura del proyecto

No se incluye la carpeta Library, ya que Unity puede regenerarla automáticamente y ocupa mucho espacio.

Carpetas principales:

- Assets/Scenes
- Assets/Scripts
- Assets/Audio
- Assets/Materials
- Assets/Prefabs

## Autor

Proyecto académico realizado para la práctica de Unity.