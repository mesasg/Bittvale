# Bittvale

Juego 2D en pixel art hecho en Unity con C#. El jugador elige un personaje, recorre una granja y entra a dos minijuegos.

Proyecto final de Lógica y Representación I (2023) · Universidad de Antioquia.

## Cómo se juega

1. **Inicio:** se elige uno de los 6 personajes (Brownie, Coco, Duuz, Fito, Nieve y Raisi). La elección se guarda y se usa en el resto del juego.
2. **Granja:** el personaje camina libremente. Al acercarse a un letrero aparece el nombre del minijuego.
3. **Lluvia de Cosechas:** caen semillas y cosechas que suman puntos, y rocas y troncos que quitan vidas. Cada cierto tiempo cae un corazón que devuelve una vida. La partida termina al perder todas las vidas y muestra el puntaje final.
4. **Laberinto:** hay que encontrar la salida para completarlo.

**Controles:** flechas del teclado o WASD.

## Aspectos técnicos

- Personajes instanciados desde *prefabs* según la selección guardada con `PlayerPrefs`.
- Cámara que sigue al jugador con Cinemachine.
- Aparición aleatoria de objetos con corrutinas (`IEnumerator` y `WaitForSeconds`).
- Colisiones 2D con etiquetas para distinguir cosechas, obstáculos y corazones.
- Sistema de vidas con corazones en la interfaz, puntaje y pantalla de fin de juego.
- Escenarios armados con *Tilemaps* y animaciones por personaje (caminar, saltar, bailar).

## Cómo abrirlo

1. Instalar **Unity 2022.3.9f1** desde Unity Hub (otras versiones 2022.3 también deberían funcionar).
2. Abrir la escena `Assets/Scenes/Start.unity` y pulsar **Play**.


## Créditos

- **Personajes:** diseño propio en pixel art.
- **Recursos gratuitos de terceros:** algunos fondos, *tilesets* (granja, gallinas, casas), la fuente *Tripfive* y los efectos de sonido. Se descargaron de bancos de recursos gratuitos y no se registró su origen. Pertenecen a sus autores.
