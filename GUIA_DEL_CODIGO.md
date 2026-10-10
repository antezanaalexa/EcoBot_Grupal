# Guía del código de EcoBot

## Cómo explicar el juego

“El jugador controla un robot que recoge residuos y los clasifica en tachos. Uso una lista con capacidad para tres objetos. GameManager controla los puntos, las vidas, el tiempo y las condiciones de victoria o derrota. La interfaz muestra esos datos y los botones llaman a funciones concretas.”

## Los 17 scripts propios

| Script | Responsabilidad y qué explicar |
| --- | --- |
| GameManager | Guarda puntos, vidas, tiempo, reciclados y estado de partida. SumarPuntos evita negativos. Finalizar muestra el resultado y detiene el tiempo. |
| PlayerController | Lee WASD, Shift y salto. CharacterController desplaza al robot y comprueba el suelo. La dirección depende de la cámara. |
| EcoBotInventario | Guarda una List<ItemResiduo>. Rechaza la recogida si alcanza su límite. Cada elemento guarda nombre y categoría. |
| ItemResiduo | Es una clase de datos dentro de EcoBotInventario.cs, no un archivo adicional. Representa un residuo en la mochila. |
| BasuraItem | Describe un objeto del suelo. Recoger intenta agregarlo y sólo lo retira si el inventario acepta. |
| CanecaReciclaje | Define la categoría permitida. Solicita sacar un objeto compatible del inventario y comunica el resultado. |
| EcoBotInteraccion | Busca el objeto más cercano dentro de un alcance. Lee E una sola vez y recoge o deposita. |
| EcoBotUI | Crea Canvas, TextMeshPro, Images, Buttons y Slider. Actualiza HUD y ventanas. Es el archivo más largo porque contiene la presentación, no todas las reglas. |
| MenuManager | Abre la escena del juego y ofrece funciones del menú. |
| RobotRojo | Construye las piezas 3D y las anima con rotaciones. No requiere Animator para el modelo nuevo. |
| EcoBotAudio | Genera pequeños tonos y conserva el volumen con PlayerPrefs. |
| EcoBotEscenario | Actualiza etiquetas, agrega el tacho de Metal y coloca hasta tres peligros. |
| EcoBotPeligro | Detecta contacto del jugador con un derrame y solicita daño. |
| EcoBotSeguridad | Devuelve al jugador al inicio si cae al vacío. |
| MirarCamara | Orienta rótulos 3D hacia la cámara en LateUpdate. |
| EnemigoIA | Código conservado para posibles enemigos: detección y persecución con NavMeshAgent. Esta versión no incorpora enemigos nuevos ni combate. |
| HealthManager | Compatibilidad: reenvía daño al GameManager. No controla otra vida independiente. |
| SoundManager | Sistema de audio original conservado. Los avisos nuevos usan EcoBotAudio. |

Hay 17 archivos .cs propios. La tabla también explica ItemResiduo, que comparte archivo con el inventario. Los scripts de los paquetes de assets no son código propio del juego.

## Qué sucede al recoger

1. EcoBotInteraccion mide la distancia del robot a los objetos.
2. Si hay uno dentro de alcance, muestra su nombre y la tecla E.
3. Al pulsar E llama a BasuraItem.Recoger.
4. EcoBotInventario.AgregarResiduo revisa si hay espacio.
5. Si está lleno devuelve false: el objeto permanece en el escenario.
6. Si hay espacio, agrega un ItemResiduo a la lista y devuelve true.
7. GameManager suma puntos; RobotRojo inicia el gesto de recogida; el objeto desaparece.
8. EcoBotUI lee la lista y actualiza los tres espacios.

## Qué sucede al depositar

CanecaReciclaje pide al inventario un residuo cuya categoría coincida con tipoPermitido. EcoBotInventario recorre la lista con un for. Si encuentra coincidencia, usa RemoveAt(i) y devuelve true. GameManager suma 50 puntos y aumenta Reciclados. Si no coincide, resta 20 sin quitar objetos. Si la mochila está vacía, sólo aparece el aviso correspondiente.

Una entrega válida retira un residuo por pulsación. No hay selección manual de un slot: se entrega el primer residuo compatible de la lista.

## Tiempo, pausa y resultado

Tiempo disminuye con Time.deltaTime, los segundos transcurridos entre cuadros. Al pausar se utiliza Time.timeScale = 0 y Pausado = true. El movimiento y la interacción comprueban EnJuego antes de actuar. Los botones siguen disponibles. Los avisos usan Time.unscaledTime para poder ocultarse incluso en pausa.

Victoria: Reciclados alcanza TotalResiduos. Derrota: Tiempo o Vidas llega a cero. Finalizar impide terminar dos veces la misma partida. Reintentar restablece timeScale y recarga la escena.

## Vida y daño

GameManager es el único dueño de Vidas. Los derrames detectan contacto mediante OnTriggerStay. RecibirDano comprueba un plazo de protección de dos segundos para evitar perder todas las vidas de inmediato. Los scripts antiguos de vida sólo llaman al GameManager.

## Robot y animaciones

RobotRojo crea esferas, cápsulas, cilindros y cubos, y los agrupa bajo articulaciones. El cuerpo tiene material rojo y detalles oscuros y metálicos. Cada cuadro se mide cuánto se desplazó el robot; si está caminando, una onda Mathf.Sin mueve alternativamente brazos y piernas. Correr aumenta la frecuencia. Recoger activa un gesto de brazo durante aproximadamente 0.55 segundos. Son animaciones geométricas por código, no clips de Animator ni un modelo 3D generado por un servicio externo de IA.

El movimiento físico lo realiza PlayerController; RobotRojo sólo cambia el aspecto. El CharacterController del jugador mantiene sus colisiones y su tamaño se ajustó al modelo.

## Relación con la PPT de UI

Canvas contiene la interfaz. Images dan fondo a las zonas de información. TextMeshPro muestra texto. Buttons ejecutan funciones mediante onClick. El Slider cambia volumen. El CanvasScaler adapta la distribución a la resolución. El flujo es menú, partida con HUD, pausa y resultados.

La UI se genera por código al iniciar para dejar conectados los elementos. Por eso los objetos nuevos aparecen en la jerarquía durante Play. También se podría construir esta misma interfaz manualmente en el editor usando los mismos componentes.

## Dónde cambiar valores

- Duración: GameManager.duracionPartida, 300 segundos por defecto.
- Vidas: GameManager.vidasMaximas, 3 por defecto y serializado en la escena.
- Mochila: EcoBotInventario.limiteInventario, 3 en la escena.
- Alcance: EcoBotInteraccion.alcance, 2.2 unidades.
- Velocidades y salto: campos de PlayerController en el Inspector del EcoBot_Jugador.
- Categoría y nombre: campos de BasuraItem o CanecaReciclaje en cada objeto.
- Puntos de recogida: BasuraItem.puntosPorRecoger. Entrega y error: GameManager.DepositarResiduo.
- Protección de daño: proximoDano = Time.time + 2f en GameManager.
- Colores, textos y tamaños de UI: EcoBotUI.
- Formas y colores del robot: RobotRojo.

Los campos serializados existentes se cambian en el Inspector: cambiar sólo el valor inicial de una variable en el código no sustituye automáticamente el valor guardado en la escena.

## Orden recomendado para estudiar

Empieza por BasuraItem, EcoBotInventario y CanecaReciclaje. Después revisa EcoBotInteraccion y GameManager. Luego estudia PlayerController. Finalmente revisa EcoBotUI, RobotRojo y el audio. No necesitas memorizar todo el constructor visual para explicar las reglas.
