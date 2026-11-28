# Reparación e integración de main — 28/11/2026

Base revisada: `origin/main` en `cdd09b3`. La reparación parte de esa versión y reúne las mejoras que habían quedado en ramas intermedias con los aportes posteriores del grupo. Conserva Unity 6000.6.0f1, los paquetes y las imágenes originales.

## Cambios recuperados y aportes del grupo

| Origen | Resultado de la revisión |
|---|---|
| PR #6–#15, conjunto `58141ca` | Solo #6 estaba en main. Se integran controles configurables, pantalla, reserva, dificultad, práctica, bonus de vuelta, combos, guardar/continuar y estadísticas, conservando su historial de commits. |
| David, `6a29eb3` / rama David | Los colores ya estaban aplicados. Se conserva el aporte y la corrección que evita perder el color al mover, girar o fijar piezas. |
| Joel, PR #1 y cambio `44ee383` | Se conserva su música. La barra ahora convierte 0–100 a 0–1, aplica la preferencia guardada al entrar al menú y responde sin afectar a los efectos. |
| Gabriel, PR #2 y #3 | Se conservan sus sonidos de rotación y líneas. Se eliminan las llamadas obsoletas y se disparan desde acciones confirmadas del controlador, sin falsos giros al reservar. |
| Jona, rama `Jona-SonidoCaidaPieza`, `daea52c` | Se recupera su archivo `caida.wav` sin cambiar sus bytes y se adapta el sonido al controlador actual. No se reintroduce el antiguo `Board.cs`. El aporte original no incluía `.meta`; se añaden los necesarios. |
| PR #16, `956aa62` | Se conserva el giro de cubo y el volteo. La animación queda dentro del tablero. El volteo usa el tiempo activo guardado: pausa y transición no consumen su intervalo, continuar recupera la orientación y reiniciar la restablece. |
| Corrección local `3bac418` | Se recupera la limpieza de las dos referencias a Board y Spawner eliminados en SampleScene. |

La barra de efectos controla los tres sonidos, incluido el de caída recuperado. Las preferencias conservan sus claves y valores anteriores. Las reglas de colocación, colisiones, rotación de piezas y puntuación por líneas no se modifican por las correcciones de audio o animación.

## Validación

La base original ejecutó 113 pruebas EditMode (112 aprobadas) y 36 PlayMode (34 aprobadas). Fallaba la conservación del color; otras dos comprobaciones aún exigían ausencia de audio y ocultar la pieza entrante, expectativas anteriores a los aportes ya integrados. Se actualizaron para comprobar los sonidos existentes y una sola pieza controlable durante la transición.

La reparación supera:

- 162 pruebas EditMode, incluidas reglas, guardados y referencias serializadas de MainMenu, Game y SampleScene.
- 57 pruebas PlayMode, incluidas navegación, pausa/opciones, Game Over, reserva, récords, modos, persistencia, estadísticas, volumen real de las fuentes, eventos de audio y giro/volteo.
- Las dos pruebas visuales incluidas en PlayMode generan 32 capturas a 1920×1080 y 1280×720. Se revisaron menú, pausa, Game Over, giro y tablero invertido; además se comprueban los límites del giro en doce posiciones.
- Compilación Windows x64 correcta: `Builds/Delivery/CUBOTRIS.exe`, tamaño total comunicado por Unity de 108.077.740 bytes. Los registros finales no contienen errores ni advertencias de compilación C#.

Los registros están en `Logs/Delivery-20261123/repair-final-*` y las capturas en `Logs/VisualEvidence`, excluidos de Git. Las pruebas aíslan los guardados, récords y estadísticas y restauran las preferencias existentes.

Los ajustes gráficos y de conexión regenerados automáticamente durante la compilación se restauraron a su versión original; no forman parte de la reparación.

## Comprobación manual

1. Abrir MainMenu con Unity 6000.6.0f1. Deben aparecer CONTINUAR, MODO, RÉCORDS, ESTADÍSTICAS y OPCIONES.
2. En Opciones, probar música al 0 %, 25 % y 100 %; volver al menú y comprobar que se conserva.
3. Jugar, girar una pieza, reservar y fijar. Solo el giro confirmado produce su efecto; la reserva no lo dispara. Fijar produce caída y limpiar una línea añade el sonido correspondiente.
4. Abrir pausa y poner efectos al 0 %. Los tres efectos deben quedar silenciados; restaurarlos para continuar.
5. Completar una vuelta y observar el giro sin superponer los paneles. Tras diez segundos de juego activo, comprobar el volteo. Pausar durante la animación y reanudar.
6. Guardar y salir con el tablero invertido. CONTINUAR debe recuperar esa orientación en pausa. REINICIAR vuelve a la orientación inicial y conserva los récords.
7. Perder, guardar el nombre, reintentar o regresar al menú. Revisar récords y estadísticas.

La percepción del balance entre sonidos y los cambios físicos de pantalla se deben comprobar también en el ejecutable, con los altavoces y monitores del equipo.
