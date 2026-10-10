# EcoBot mejorado

## Abrir el proyecto

1. Extrae este ZIP completo.
2. En Unity Hub, selecciona Add / Add project from disk y elige la carpeta EcoBot_Mejorado (la que contiene Assets, Packages y ProjectSettings).
3. Usa Unity 6000.4.8f1, versión registrada en el proyecto original. Espera la importación y descarga de sus paquetes.
4. Abre Assets/Scenes/MenuPrincipal.unity y pulsa Play.
5. Entra con JUGAR. También puedes probar directamente Assets/Scenes/Demo_Scene_1.unity.

El robot nuevo y la interfaz se construyen al pulsar Play. En el editor, fuera de Play, todavía verás la interfaz y el personaje originales. Se conservan para poder comparar. No hay que conectar manualmente los botones nuevos.

## Qué se mejoró

- Robot rojo original de formas redondeadas, con ojos grandes, antenas, luz y mochila recolectora. Sus piezas se mueven al caminar, correr y recoger.
- Menú principal con jugar, instrucciones, audio, créditos y salir. El menú muestra el robot 3D.
- HUD con vida, puntos, cinco minutos, progreso de reciclaje y mochila de tres espacios.
- Pausa con Esc y pantallas de victoria o derrota con reintento y regreso al menú.
- Una sola fuente de puntos y vida: GameManager. Se eliminaron las cuentas independientes del inventario y jugador.
- Una sola interacción por pulsación de E, sobre el objeto más cercano dentro de 2.2 unidades.
- Se corrigieron categorías y nombres según los modelos del escenario. Se eliminaron seis componentes BasuraItem duplicados: quedan 26 objetos recogibles.
- Las latas se clasifican como Metal. Se agregó un quinto tacho, reutilizando el modelo existente.
- Avisos para mochila llena, mochila vacía, recogida y clasificación correcta o incorrecta.
- Hasta tres derrames morados señalizados generan daño; se colocan sobre superficies detectadas cerca de residuos orgánicos. La protección entre daños dura dos segundos.
- Regreso al inicio con pérdida de una vida si el jugador cae muy por debajo del nivel.
- Efectos breves generados por código y volumen guardado. No se agregó música nueva.
- Se conserva el escenario, la cámara, el movimiento y los recursos originales.

## Reglas de esta versión

Recoger suma 10 puntos y ocupa un espacio. Depositar correctamente suma 50 puntos y recicla un objeto. Equivocarse resta 20 puntos, sin consumir el objeto. El puntaje nunca baja de cero. Se gana cuando los 26 objetos están depositados; se pierde al agotar el tiempo o las tres vidas. Recoger todo sin entregarlo no termina la misión.

## Modelo editable

Assets/Art/EcoBotRojo/EcoBotRojo.obj y EcoBotRojo.mtl contienen el modelo por piezas, importable en Blender. Vista_RobotRojo.png es una vista de esa geometría, no una captura del juego.

El robot jugable se genera con RobotRojo.cs a partir de piezas de Unity. La malla OBJ es su equivalente editable. No tiene un esqueleto humanoide ni clips de Animator: las articulaciones se animan por código.

Abrir_Robot_en_Blender.py importa el OBJ y guarda EcoBotRojo.blend cuando lo ejecutas desde Blender 4.x o posterior. Blender no se ejecutó durante esta entrega; no se incluye un .blend ya generado.

## Verificación y límite de esta entrega

Se revisó la sintaxis de los 17 scripts propios con un analizador de C#, las referencias de escena a scripts, las categorías, la ausencia de componentes de recogida duplicados, la geometría exportada y el contenido del ZIP. No se dispone del Editor de Unity en el entorno de preparación: no se realizó compilación con Unity, prueba de Play Mode ni generación de ejecutable. Esta es una versión preparada para probar en Unity, no una entrega validada en ejecución.

Comprobaciones al abrir: caminar/correr/saltar; recoger tres objetos y rechazar un cuarto; entregar en el tacho correcto y en otro incorrecto; pausar y reanudar; agotar el tiempo; recibir daño en un derrame; reintentar; volver al menú y comprobar el volumen. La colocación de derrames y del quinto tacho debe confirmarse visualmente durante esa prueba.

Lee GUIA_DEL_CODIGO.md para aprender y explicar cada sistema.
