# CUBOTRIS · Plan de implementación del **Modo Vuelta**

> Documento para implementar con IA (Claude Code, Codex o similar), rama por rama, sobre el `main` actual del repo `Arenazcruz/CUBOTRIS` (revisado el 28-11-2026, último merge: PR #27 *combos*).
> Sugerencia: guárdalo en el repo como `Documentation/50-modo-vuelta.md`, junto a los otros documentos de funcionalidades.

---

## 0. TL;DR

| Qué cambia | Hoy | Modo Vuelta |
|---|---|---|
| Las 4 caras | Tableros independientes de 10×20 | Siguen siendo 4 tableros de 10×20, pero **unidos como los 4 lados de un cuadrado**: forman un anillo de 40 columnas |
| Cuándo se borra una línea | Fila llena de pared a pared en **una** cara | Cuando una cadena de bloques **da la vuelta completa al cubo y se toca a sí misma** |
| Forma de la línea | Recta | Puede subir o bajar **1 celda** entre columnas vecinas (contorno) |
| Qué pasa al borrar | Las filas de arriba bajan | En cada columna se quita 1 bloque y **todo lo que estaba encima baja 1**; lo que estaba debajo se queda. El perfil de arriba baja parejo, pero **por dentro las filas quedan en escalones** con la forma de la vuelta |
| Piezas | 7 tetrominós | 7 clásicos + **6 nuevas** (de 1, 2, 3 y 5 bloques) que se desbloquean |
| Giro del cubo | Tras cada pieza fijada | Igual (ya está hecho) |

La lógica nueva cabe en **un detector de vueltas** de unas 40 líneas y **una operación de caída por columna**. El resto es integración, interfaz y guardado.

---

## 1. Decisiones de diseño (y por qué)

Tu idea tenía algunos huecos que hay que cerrar antes de programar. Cuando el detalle es ambiguo, la IA inventa algo distinto en cada rama. Esto es lo que asumí. Si algo no te convence, cámbialo **aquí** antes de pasárselo a la IA.

1. **"Cuadrado de 3×3".** Lo interpreté como la vista desde arriba: el cubo es el centro y las 4 caras son los 4 lados del cuadrado. Cada cara sigue siendo de **10 columnas**, porque un tablero de 3 columnas no se puede jugar. El ancho queda como parámetro (`FaceWidth`) por si quieren probar con 8.
2. **Cómo se unen las caras.** La columna 9 de una cara toca la columna 0 de la siguiente, y la cara D cierra con la A. No hay columnas compartidas en las esquinas. **Por qué:** así el anillo es una sola grilla de 40×20 con borde circular, y la matemática sale simple.
3. **La pieza activa no cruza esquinas.** Solo se mueve dentro de la cara visible. **Por qué:** el jugador ve una sola cara a la vez. Una pieza que se escapa a una cara que no ves se siente injusta. Queda como posible extra para el futuro.
4. **Qué cuenta como "vuelta" (lo más importante).** Una vuelta es un camino de bloques que:
   - tiene **exactamente 1 bloque en cada una de las 40 columnas**,
   - entre columnas vecinas sube o baja **como mucho 1 fila** (`EscalonMaximo = 1`; con `0` sería una fila plana clásica alrededor del cubo),
   - y **se cierra**: la última columna de la cara D conecta con la primera de la A con la misma regla.

   **Por qué exactamente 1 por columna:** así "todos los bloques bajan una unidad" queda perfectamente definido. Cada columna pierde un bloque, y todo lo de encima baja 1.
5. **Si hay varias vueltas posibles,** se borra la **más baja** (menor suma de alturas) y se vuelve a buscar hasta que no quede ninguna. Varias de una vez cuentan como **multi-vuelta**.
6. **Dónde aparece la irregularidad (lo comprobé con código).** Como cada columna pierde exactamente 1 bloque, **el perfil de arriba baja parejo y conserva su forma**. Si el perfil estaba plano, sigue plano un piso más abajo. Lo que se deforma es **el interior**. Un bloque que estaba encima de la vuelta baja 1. Uno que estaba debajo, en una columna donde la vuelta pasaba más alta, se queda. Una fila que era recta y cruzaba la franja de la vuelta queda **partida en escalones**, y las vueltas a medio armar se tuercen. Eso es lo que el jugador tiene que aprender a manejar.

   > **Variante B, por si quieren que se deforme la superficie de arriba:** que la vuelta pueda tener **tramos verticales** (varias celdas en una misma columna, conectadas arriba, abajo o al costado). Las columnas con tramo vertical pierden más bloques que las otras, y así el perfil de arriba se hunde justo ahí. Contra: ya no es "todo baja una unidad", y el detector pasa a ser una búsqueda de ciclo en una grilla, que es más compleja. Recomiendo **empezar con la regla de 1 por columna** (ramas 2 a 4) y probar la variante B solo si el juego se siente plano.
7. **Lo que ya existe y cómo convive:**
   - **Basura por cara:** se queda. Empuja filas en una sola cara, y eso desnivela el anillo. Encaja con la idea.
   - **Bonus de vuelta (4 caras con línea):** **se apaga en Modo Vuelta**, porque ahora cada vuelta ya pasa por las 4 caras por definición.
   - **Práctica por cara:** juega con las **reglas clásicas**, porque una cara sola no puede cerrar un anillo.
   - **Combos, reserva, fantasma, dificultad, volteo cada 10 s, estadísticas:** siguen igual. El volteo solo es visual (`FaceTransitionView.Flip`).
8. **Modo Clásico se conserva.** Es la red de seguridad: los ~30 archivos de tests actuales prueban las reglas clásicas. Si se reemplazan, se rompen todos. Por eso se agrega la regla nueva **al lado** y `GameController` elige cuál usar.

### Valores iniciales (para ajustar jugando)

| Parámetro | Valor | Dónde |
|---|---|---|
| `FaceWidth` | 10 | `CubotrisSession` |
| `EscalonMaximo` | 1 | `RingLineRule` |
| Puntos por 1 / 2 / 3 / 4+ vueltas | 400 / 1000 / 1800 / 3000 | `RingLineRule.Points` |
| Velocidad sube cada | 3 vueltas (en vez de 10 líneas) | `FallSettings.linesPerStep` en Modo Vuelta |
| Piezas nuevas | Tri-I y Tri-L desde el inicio · Dupla y Punto tras 2 vueltas · Puente y Escalera tras 4 vueltas | `PieceBag` |

400 puntos por vuelta porque una vuelta son 40 bloques, lo mismo que 4 líneas sueltas (4 × 100).

---

## 2. Cómo se juega la nueva versión (resumen detallado)

**La idea en una frase:** cuatro tableros rodean un cubo, y para borrar tienes que cerrar una línea que dé la vuelta entera, aunque no sea recta.

### Lo básico
- Ves **una cara** a la vez. Mueves, rotas, guardas y sueltas la pieza como en cualquier Tetris.
- Cuando la pieza se fija, **el cubo gira a la izquierda** y aparece la cara siguiente (A → B → C → D → A…). La pieza que viene cae en esa otra cara.
- Si en **cualquier** cara una pieza nueva ya no cabe arriba, se acaba la partida.

### Cerrar una vuelta
- Una línea ya no va de pared a pared: **rodea el cubo**. Empieza en la cara A, pasa por B, C y D, y vuelve a tocarse a sí misma en A.
- La línea **no tiene que ser recta**. Entre una columna y la siguiente puede subir o bajar **un escalón**. Lo que no puede es tener huecos ni saltos de 2.
- Como solo ves una cara, la **cinta del anillo** (abajo en la pantalla) te muestra las 4 caras desenrolladas, tu mejor tramo ("34/40") y las columnas que faltan, marcadas en rojo.

### Lo que pasa al cerrarla
1. Los bloques de la vuelta se iluminan en las 4 caras y desaparecen.
2. En cada columna, **todo lo que estaba encima baja 1**.
3. Lo que estaba **debajo** de la vuelta se queda donde estaba. Arriba todo se ve igual, un piso más bajo. Pero por dentro, las filas que cruzaban la vuelta quedan **en escalones**: lo que era recto ahora sube y baja.
4. Las vueltas que tenías a medio armar se tuercen, y la próxima tendrá que adaptarse a esos escalones. Por eso cada partida va armando un relieve interno distinto.

### Piezas nuevas
- Además de las 7 clásicas aparecen piezas chicas para **rellenar escalones** y piezas raras de 5 bloques **para relieves complicados**.
- La siguiente pieza y la reserva funcionan igual con las nuevas.

### Estrategia (lo que el jugador va a descubrir)
- **Construir parejo en las 4 caras.** Una cara muy alta y otra muy baja nunca se conectan, porque solo se puede subir de a 1.
- **Las esquinas importan.** El paso entre caras también tiene que respetar el escalón de 1.
- **Las piezas chicas arreglan esquinas.** Guarda una Dupla o una Tri-L en reserva para el escalón que falta.
- **La basura desnivela una cara** de golpe: aprovéchala o córrela antes.
- **Multi-vuelta:** si apilas varias vueltas casi completas, una pieza puede cerrar 2 o 3 a la vez y dar muchos más puntos.

### Puntos
| Acción | Puntos |
|---|---|
| 1 vuelta | 400 |
| 2 vueltas a la vez | 1000 |
| 3 vueltas a la vez | 1800 |
| 4 o más | 3000 |
| Combo (vueltas en piezas seguidas) | +50 × (cadena − 1), igual que ahora |

---

## 3. Mapa del código actual (lo que toca cada cambio)

| Archivo | Qué hace hoy | Qué cambia |
|---|---|---|
| `Gameplay/BoardState.cs` | Grilla de una cara, `ClearFullRows`, basura | + `RemoveAndDrop(x, y)` |
| `Gameplay/TetrisGame.cs` | Pieza activa, fijado, puntaje; llama a `Board.ClearFullRows()` | La limpieza y el puntaje pasan por un `ILineRule` inyectado |
| `Gameplay/CubotrisSession.cs` | 4 caras, cara activa, basura, bonus de vuelta | Crea la regla Anillo, expone `LastLoops`, apaga el bonus de vuelta en Modo Vuelta |
| `Gameplay/TetrominoData.cs` | `enum TetrominoType {I,O,T,S,Z,J,L}` y formas de **4 celdas fijas** | Formas de largo variable + 6 tipos nuevos **al final** del enum |
| `Gameplay/SevenBag.cs` | Bolsa de 7 | Nueva `PieceBag` (7 + 1 extra desbloqueada) |
| `Gameplay/SessionSnapshot.cs` | Guardado versión 1 (asume bolsa de 7, celdas ≤ 6) | Versión 2 con `lineRule`; sigue leyendo la versión 1 como Clásico |
| `Gameplay/BoardView.cs`, `GameHudView.cs`, `HoldView.cs` | Arrays de **4** bloques | Arrays de `MaxCells = 5` |
| `Editor/FeatureAuthoring*.cs` | Arma escenas y HUD por código | Crear 5 bloques y los nuevos paneles |
| `Gameplay/DifficultyRules.cs` (`GameSelection`) | Guarda dificultad en PlayerPrefs | + `LineRule` (Vuelta / Clásico) |
| `UI/MainMenuController.cs` | Menú principal | Selector de modo |
| `Gameplay/RotationBonusView.cs` | Muestra el bonus de 4 caras | Se oculta en Modo Vuelta |

**Ojo con 3 trampas del código actual:**
- `TetrominoData.Cells` crea `new Vector2Int[4]`. Una pieza de 5 bloques **revienta** ahí.
- `SpawnPiece` aparece en `y = Height - 2`. Una forma con celdas en `dy = 2` queda fuera del tablero y da **game over instantáneo**. Ninguna forma puede tener celdas por encima de `dy = 1` en su rotación 0.
- `SnapshotCheck.Validate` rechaza bolsas que no tengan exactamente 7 piezas distintas, y celdas mayores a 6. Sin la versión 2, **guardar y continuar se rompe** en cuanto aparezca una pieza nueva.

---

## 4. Arquitectura del cambio

```
TetrisGame ──usa──► ILineRule
                     ├─ ClassicLineRule  → board.ClearFullRows()     (tests actuales)
                     └─ RingLineRule     → RingLoopFinder + RemoveAndDrop en las 4 caras
CubotrisSession ── elige la regla según GameSelection.LineRule (práctica = siempre Clásico)
Vistas ── leen session.LastLoops para animar; RingStripView dibuja la cinta; CubeMapView el mapa 3×3
```

**Por qué un `ILineRule` inyectado y no un `if (modo == Vuelta)` en `TetrisGame`:** `TetrisGame` solo conoce **una** cara, pero la vuelta necesita ver las **cuatro**. La sesión sí las conoce, así que es la sesión la que le pasa la regla al juego. Es el mismo patrón que ya usa el proyecto con `nextBoard` y `afterLock` (callbacks que la sesión inyecta en el juego).

### Código de referencia del detector (probado)

Lo probé con casos de fila plana, hueco, zigzag, escalón de 2, cierre entre la cara D y la A, y caída posterior. Pásaselo a la IA tal cual, porque es la pieza donde más fácil se equivoca.

```csharp
using System;

namespace Cubotris.Gameplay
{
    /// <summary>
    /// Busca una "vuelta": un camino cerrado con exactamente un bloque por columna del anillo,
    /// donde columnas vecinas difieren como mucho en maxStep filas. Devuelve la más baja o null.
    /// </summary>
    public static class RingLoopFinder
    {
        public static int[] FindLowest(Func<int, int, bool> filled, int width, int height, int maxStep = 1)
        {
            int[] best = null;
            long bestSum = long.MaxValue;
            var cost = new long[width, height];
            var prev = new int[width, height];

            // Se fija la altura de la columna 0 y se recorre el anillo con programación dinámica.
            for (int y0 = 0; y0 < height; y0++)
            {
                if (!filled(0, y0)) continue;
                for (int x = 0; x < width; x++)
                    for (int y = 0; y < height; y++) { cost[x, y] = long.MaxValue; prev[x, y] = -1; }
                cost[0, y0] = y0;

                for (int x = 1; x < width; x++)
                    for (int y = 0; y < height; y++)
                    {
                        if (!filled(x, y)) continue;
                        for (int d = -maxStep; d <= maxStep; d++)
                        {
                            int py = y + d;
                            if (py < 0 || py >= height || cost[x - 1, py] == long.MaxValue) continue;
                            long c = cost[x - 1, py] + y;
                            if (c < cost[x, y]) { cost[x, y] = c; prev[x, y] = py; }
                        }
                    }

                // Cierre: la última columna debe tocar a la primera con la misma regla.
                for (int y = 0; y < height; y++)
                {
                    long c = cost[width - 1, y];
                    if (c == long.MaxValue || Math.Abs(y - y0) > maxStep || c >= bestSum) continue;
                    bestSum = c;
                    best = new int[width];
                    best[width - 1] = y;
                    for (int x = width - 1; x > 0; x--) best[x - 1] = prev[x, best[x]];
                }
            }
            return best;
        }
    }
}
```

Costo: 20 × 40 × 20 × 3 ≈ 48 000 pasos por pieza fijada. No se nota.

**Anillo virtual sobre las caras** (sin cambiar cómo se guardan):
`filled(x, y) => Faces[x / FaceWidth][x % FaceWidth, y].HasValue`

**Caída por columna** (nuevo en `BoardState`):
`RemoveAndDrop(x, y)` borra `(x, y)`, baja una celda todo lo que hay en `x` por encima de `y` (tipo y color), deja vacía la fila superior y suma `Version++`.

---

## 5. Ramas (en orden) con prompt listo para la IA

Las reglas del inge siguen igual: **una rama por cambio pequeño**, nombre `Persona-Funcionalidad`, PR a `main` con **asgorex** de revisor, commit que describa lo que se agrega, `main` siempre corriendo, y video de hasta 720p si se puede. Se pueden repartir entre el equipo, respetando el orden de las dependencias.

### Prompt base (pegar al inicio de cada sesión con la IA)

```text
ROL: Eres un desarrollador senior de Unity 6 (6000.6) y C#, y trabajas en CUBOTRIS, un Tetris
de 4 caras que giran como un cubo. El proyecto ya tiene tests EditMode y PlayMode en Assets/Tests.

CONTEXTO: Lee primero Documentation/50-modo-vuelta.md (secciones 1, 3 y 4). La lógica está en
Assets/Scripts/Gameplay (namespace Cubotris.Gameplay). Las escenas y el HUD se arman con
scripts de Assets/Editor/FeatureAuthoring*.cs: no edites los .unity a mano si un script de
authoring puede generarlo.

REGLAS:
- Haz SOLO lo que pide la tarea de esta rama. Nada de refactors extra.
- El Modo Clásico no cambia: todos los tests existentes deben seguir pasando.
- Agrega tests EditMode para toda lógica nueva (estilo de los tests existentes).
- Comentarios cortos en español explicando el porqué, como en el resto del código.
- Al final dime: archivos tocados, cómo probarlo a mano en Unity y el mensaje de commit
  (en español, describiendo lo que se agrega).

TAREA DE ESTA RAMA:
<pegar aquí el bloque "Tarea" de la rama>
```

**Por qué un prompt base separado:** la IA no recuerda nada entre sesiones. Si cada vez le das el mismo contexto y las mismas reglas, todas las ramas salen con el mismo estilo y ninguna rompe lo de las otras. La tarea específica va al final porque es lo último que lee y lo que más pesa.

---

### Rama 1 · `Jona-ReglaDeLineaInyectable`
**Objetivo:** preparar el terreno sin cambiar nada visible.
**Depende de:** nada.

```text
Tarea:
1. Crea Gameplay/LineRules.cs con:
   public interface ILineRule { int Clear(BoardState activeBoard); int Points(int cleared); }
   public sealed class ClassicLineRule : ILineRule  // Clear = activeBoard.ClearFullRows(); Points = 0/100/300/500/800
2. En TetrisGame agrega un parámetro opcional ILineRule lineRule = null (null = ClassicLineRule) al
   constructor público y al constructor de snapshot. LockAndSpawn usa lineRule.Clear(Board) y
   lineRule.Points(cleared) en vez de Board.ClearFullRows() y del switch de puntos.
3. No cambies ningún otro comportamiento.
Criterio de aceptación: todos los tests existentes pasan sin tocarlos.
```

### Rama 2 · `Jona-DetectorDeVuelta`
**Objetivo:** la lógica pura que encuentra vueltas. Todavía sin conectar al juego.
**Depende de:** nada (puede ir en paralelo con la 1).

```text
Tarea:
1. Crea Gameplay/RingLoopFinder.cs EXACTAMENTE con el código de referencia de la sección 4 del documento.
2. Crea Tests/EditMode/RingLoopFinderTests.cs con estos casos en un anillo de 40×20:
   - fila 0 llena → devuelve 40 ceros
   - fila 0 con un hueco → null
   - contorno en zigzag con escalones de 1 → devuelve ese contorno
   - escalón de 2 → null con maxStep 1, encontrado con maxStep 2
   - alturas 0,1,2,3 por cara (el cierre D→A salta 3) → null
   - dos vueltas posibles → devuelve la de menor suma de alturas
Criterio: tests verdes.
```

### Rama 3 · `Jona-CaidaPorColumna`
**Objetivo:** la operación "quitar un bloque y bajar lo de arriba".
**Depende de:** nada.

```text
Tarea:
1. En BoardState agrega public void RemoveAndDrop(int x, int y): borra la celda (tipo y color),
   baja 1 todo lo que hay en la columna x por encima de y, deja vacía la fila superior, Version++.
   Lanza ArgumentOutOfRangeException fuera de rango.
2. Tests: columna con bloques en 0..5, RemoveAndDrop(x,2) → quedan 0..4 contiguos, y el color de la
   celda 3 original ahora está en la 2. Las columnas vecinas no cambian.
```

### Rama 4 · `Jona-ReglaVueltaEnSesion`
**Objetivo:** cerrar vueltas de verdad en la lógica de la partida.
**Depende de:** 1, 2 y 3.

```text
Tarea:
1. Crea public enum LineRuleKind { Clasico, Vuelta } y RingLineRule : ILineRule, que recibe las 4 caras,
   FaceWidth y EscalonMaximo (1). Clear(): mientras RingLoopFinder encuentre una vuelta en el anillo virtual
   (filled(x,y) => Faces[x / FaceWidth][x % FaceWidth, y].HasValue), aplica RemoveAndDrop en cada columna
   (cara = x / FaceWidth, columna local = x % FaceWidth), guarda el camino en LastLoops y cuenta.
   Points: 1→400, 2→1000, 3→1800, 4+→3000.
2. CubotrisSession: nuevo parámetro opcional LineRuleKind lineRule = LineRuleKind.Clasico (por defecto
   Clasico, para no romper tests). En práctica (practiceFace >= 0) siempre Clasico. Expone LineRule y LastLoops.
   En Vuelta no sumes CycleClearMask ni RotationBonus (CompletedRotations sí se sigue contando).
   En Vuelta la velocidad sube cada 3 vueltas (copia de FallSettings con linesPerStep = 3).
3. Tests de sesión: armar las 4 caras dejando un hueco en el anillo, fijar la pieza que lo cierra
   → LastClearCount == 1, +400 puntos, cada columna bajó 1, y un bloque que estaba debajo del contorno
   en una columna alta NO se movió (comprueba los escalones).
```

### Rama 5 · `Jona-ModoVueltaEnMenu`
**Objetivo:** que se pueda jugar.
**Depende de:** 4.

```text
Tarea:
1. GameSelection.LineRule guardado en PlayerPrefs ("Cubotris.LineRule.v1"), por defecto Vuelta.
2. GameController crea y reinicia la sesión con GameSelection.LineRule.
3. Selector "MODO: VUELTA / CLÁSICO" en el menú principal, creado desde FeatureAuthoring (sigue el patrón de Modes).
4. En el HUD, en Modo Vuelta la etiqueta "LÍNEAS" pasa a "VUELTAS" y RotationBonusView se oculta.
Criterio: en Play se cierra una vuelta a mano; el Clásico sigue igual.
```

### Rama 6 · `Jona-CintaDelAnillo`
**Objetivo:** que el jugador vea las 4 caras unidas y qué le falta.
**Depende de:** 4.

```text
Tarea:
1. RingProgress.Best(filled, width, height, maxStep): el tramo más largo de columnas CONSECUTIVAS (circular)
   que se puede unir con escalones <= maxStep, devolviendo largo, inicio y alturas. Con tests.
2. RingStripView : MaskableGraphic (como MiniBoardView). Dibuja las 40 columnas como perfil de alturas,
   separadores de cara A|B|C|D, la cara activa resaltada, el mejor tramo en blanco y las columnas que faltan
   en rojo. Texto "34/40".
3. Agrégalo abajo del tablero desde FeatureAuthoring. Se actualiza cuando cambia la Version de alguna cara.
```

### Rama 7 · `Jona-MapaCubo3x3`
**Objetivo:** el mapa de dónde estás.
**Depende de:** 5.

```text
Tarea: CubeMapView, una grilla 3×3 vista desde arriba: el centro es el cubo y los 4 lados son las caras A,B,C,D.
La activa va resaltada y la siguiente con flecha. Gira (rotación Z de 90° con interpolación) en sincronía con
FaceTransitionView.Duration cada vez que cambia la cara. Lo crea FeatureAuthoring en el panel de caras.
```

### Rama 8 · `Jona-AnimacionVuelta`
**Objetivo:** que cerrar una vuelta se sienta.
**Depende de:** 4 y 6.

```text
Tarea: al haber LastLoops nuevas, ilumina esas celdas en la cara visible y en la cinta (0.25 s), y después
anima la caída de 1 celda (0.15 s). Reproduce SonidoLinea (ya existe en Gameplay/Audio); si son 2 o más
vueltas, súbele el pitch. No bloquees el input más de 0.4 s en total. No cambies la lógica: solo vistas.
```

### Rama 9 · `Jona-PiezasDeTamanoVariable`
**Objetivo:** permitir piezas que no tengan 4 bloques, sin agregar ninguna todavía.
**Depende de:** nada (pero conviene después de la 5).

```text
Tarea:
1. TetrominoData: las formas pasan a Vector2Int[][] de largo variable; Cells() devuelve un array del largo
   de la forma. const int MaxCells = 5. Agrega un flag de pivote por forma (entero o medio, como la I hoy).
2. BoardView, GameHudView (nextBlocks), HoldView y FeatureAuthoring usan MaxCells (5) en vez de 4 y ocultan
   los bloques que sobran.
Criterio: los tests existentes pasan; en Play se ve todo igual que antes.
```

### Rama 10 · `Jona-PiezasNuevas`
**Objetivo:** agregar las 6 piezas.
**Depende de:** 9.

```text
Tarea: agrega al FINAL del enum TetrominoType (para no cambiar los números guardados de las clásicas):
  Punto  (1): (0,0)                                        pivote: no rota
  Dupla  (2): (0,0) (1,0)                                  pivote medio
  TriI   (3): (-1,0) (0,0) (1,0)                           pivote entero
  TriL   (3): (0,0) (1,0) (0,1)                            pivote entero
  Puente (5): (-1,0) (0,0) (1,0) (-1,1) (1,1)              pivote entero
  Escalera(5): (-1,-1) (0,-1) (0,0) (1,0) (1,1)            pivote entero
Regla: ninguna celda con dy > 1 en rotación 0 (aparecen en y = Height-2).
Tests: 4 rotaciones vuelven al inicio; las celdas siguen conectadas; cada una aparece y cabe en un tablero vacío.
```

### Rama 11 · `Jona-BolsaConDesbloqueo`
**Objetivo:** que las piezas nuevas salgan de forma justa.
**Depende de:** 4 y 10.

```text
Tarea: PieceBag : IPieceSource. Cada bolsa trae las 7 clásicas + 1 extra al azar entre las desbloqueadas,
todas mezcladas. Desbloqueo por vueltas totales: 0 → TriI, TriL · 2 → Dupla, Punto · 4 → Puente, Escalera.
Clásico sigue usando SevenBag. Usa StatefulRandom para que sea guardable. Avisa en el HUD
("¡PIEZA NUEVA: PUENTE!") al desbloquear. Tests: la bolsa sin desbloqueos trae 8 piezas y las 7 clásicas
siempre están; con semilla fija la secuencia se repite.
```

### Rama 12 · `Jona-GuardadoVersion2`
**Objetivo:** que guardar y continuar funcione con todo lo nuevo.
**Depende de:** 4 y 11.

```text
Tarea: SessionSnapshot version 2 con lineRule, bolsa de 7 u 8 (PieceBag: piezas, cursor, random, vueltas totales)
y LastClearCount de hasta 20 en Vuelta. Celdas válidas: -1 hasta el último valor del enum. Un guardado
version 1 se carga como Clásico. Actualiza SnapshotCheck. Tests: ida y vuelta en Vuelta con una pieza nueva
activa y otra en reserva; un archivo v1 viejo sigue cargando.
```

### Rama 13 · `Jona-DocModoVuelta`
**Objetivo:** dejar el documento y la ayuda del juego al día.

```text
Tarea: guarda este documento como Documentation/50-modo-vuelta.md con los valores finales que quedaron tras
probar, y actualiza ControlsHint o el panel de ayuda con una línea: "Cierra una línea que dé la vuelta al cubo".
```

### Orden y paralelismo

```
1 ─┐
2 ─┼─► 4 ─► 5 ─► 7
3 ─┘     ├─► 6 ─► 8
         └─────────────┐
9 ─► 10 ───────────────┴─► 11 ─► 12 ─► 13
```
Las ramas 1, 2, 3 y 9 se pueden hacer a la vez por personas distintas.

---

## 6. Cómo trabajar con la IA (flujo recomendado)

1. `git checkout main && git pull`, y crea la rama.
2. Pega el **prompt base + la tarea**. Pide primero **solo el plan de archivos** ("no escribas código todavía, dime qué vas a tocar"). Corrígelo si se sale del alcance. **Por qué:** es mucho más barato corregir un plan de 10 líneas que 300 líneas de código mal encaminado.
3. Deja que implemente y **corre los tests en Unity** (Window → General → Test Runner, EditMode y PlayMode).
4. Si algo falla, pásale **el error exacto** del Test Runner o de la consola, no "no funciona".
5. Pruébalo en Play, graba el video a 720p, haz el commit con el mensaje que te propuso y abre el PR con asgorex.
6. Haz el merge solo si `main` sigue corriendo sin errores.

---

## 7. Riesgos y cómo se cubren

| Riesgo | Señal | Mitigación |
|---|---|---|
| Demasiado difícil (40 bloques por vuelta) | Nadie cierra una vuelta en 3 minutos | Probar `FaceWidth = 8`, `EscalonMaximo = 2`, o más piezas chicas |
| Muy fácil con escalón 2 | Vueltas casi gratis | Volver a 1 y subir el puntaje de multi-vuelta |
| Romper tests clásicos | Test Runner en rojo después de la rama 1 | Clásico es el valor por defecto en el constructor; no tocar `ClearFullRows` |
| Game over al aparecer piezas de 5 | Se pierde apenas sale Escalera | Regla de `dy ≤ 1` y test de "cabe en tablero vacío" |
| Guardados viejos inválidos | "Formato de partida incompatible" | v1 se carga como Clásico (rama 12) |
| Conflictos entre ramas en escenas `.unity` | Merge con cientos de líneas | Generar UI desde FeatureAuthoring; una persona por escena a la vez |

## 8. Checklist de entrega
- [ ] Cada rama con su PR, asgorex como revisor y commit descriptivo
- [ ] Video corto (máx. 720p) por rama visible
- [ ] `main` corre sin errores y el Test Runner está en verde
- [ ] PDF final con los enlaces a cada PR y rama, y lo que agrega cada una

---

## 9. Estado final de la implementación (28-11-2026)

Las 13 ramas están hechas en local, en el orden del documento, cada una con su commit. Tests al cerrar la rama 13, con todas las ramas integradas: **214 EditMode y 61 PlayMode en verde** (Unity 6000.6.0f1, modo batch).

### Valores finales

Se mantienen los **valores iniciales** de la sección 1: todavía no hubo partidas de prueba del grupo para ajustarlos. Si al jugar aparece alguna de las señales de la sección 7, se cambian en estos lugares:

| Parámetro | Valor | Dónde quedó |
|---|---|---|
| `FaceWidth` | 10 | `CubotrisSession.FaceWidth` |
| `EscalonMaximo` | 1 | `RingLineRule.EscalonMaximo` |
| Puntos por 1 / 2 / 3 / 4+ vueltas | 400 / 1000 / 1800 / 3000 | `RingLineRule.Points` |
| Velocidad sube cada | 3 vueltas | `CubotrisSession.RingLinesPerStep` |
| Desbloqueos | 0 → TriI, TriL · 2 → Dupla, Punto · 4 → Puente, Escalera | `PieceBag.Unlocks` |
| Máximo de vueltas por pieza en el guardado | 20 | `SnapshotCheck.MaxRingClear` |

### Scripts de authoring nuevos

Se ejecutan con `Unity -batchmode -projectPath . -executeMethod FeatureAuthoring.<Método>`:

| Método | Rama | Qué crea |
|---|---|---|
| `LineRuleMode` | 5 | Botón "MODO: VUELTA / CLÁSICO" en el menú y `LineRuleHud` (VUELTAS / oculta el bonus de 4 caras) |
| `RingStrip` | 6 | `RingStripPanel` debajo del tablero |
| `CubeMap` | 7 | Mapa 3×3 junto al título "CUATRO CARAS" |
| `RingClear` | 8 | Objeto `RingClearAnimation` |
| `PieceCells` | 9 | Quinto bloque en la siguiente pieza, el fantasma y la reserva |
| `PieceUnlock` | 11 | Aviso "¡PIEZA NUEVA: …!" sobre el tablero |

### Decisiones tomadas al implementar (no estaban cerradas en el plan)

- **Tests existentes que se tocaron.** La rama 1 no tocó ninguno. En la rama 5, `GameIntegrationTests` fija el modo Clásico en su `SetUp` (igual que ya hacía con la dificultad), porque el Modo Vuelta pasa a ser el predeterminado, y el recorrido del menú pasa por el botón nuevo. En la rama 9, los tests que contaban "4 bloques" ahora cuentan `MaxCells` creados y tantos visibles como celdas tenga la pieza.
- **Cinta del anillo (rama 6):** solo se ve en Modo Vuelta. Se oculta con alfa para que siga escuchando a la sesión. Un tramo de 40 columnas que no cierra cuenta como 39.
- **Mapa 3×3 (rama 7):** la cara activa queda siempre abajo y la siguiente a la derecha, con la flecha. El giro usa el mismo progreso que `FaceTransitionView`.
- **Animación (rama 8):** 0.25 s de destello + 0.15 s de caída, dentro del giro de cara (0.45 s), así que no bloquea el input más tiempo. El sonido es el `SonidoLinea` de siempre, que ya sube el pitch con 2 o más vueltas. La rama 8 incluye la 5 para poder verla en juego.
- **Piezas nuevas (rama 10):** reutilizan la textura de una clásica (`TetrominoData.SpriteIndex`); el color lo pone cada pieza.
- **Aviso de desbloqueo (rama 11):** no se anuncian TriI y TriL, que están desde el inicio.
- **Guardado (rama 12):** en Clásico, celdas, reserva y pieza activa siguen limitadas a las 7 piezas originales. En Vuelta se acepta hasta el último valor del enum y la pieza extra de la bolsa debe estar desbloqueada.
- **Ayuda (rama 13):** la línea "Cierra una línea que dé la vuelta al cubo" aparece en `ControlsHint` solo en Modo Vuelta.
- **Conflicto en `Game.unity` al integrar (rama 13):** se resolvió como dice la sección 7. Se tomó la escena de la rama 12 y se volvieron a ejecutar `RingStrip`, `CubeMap` y `RingClear`.

### Pendiente del grupo

- Jugar y ajustar los valores de la tabla anterior.
- Video de hasta 720p por rama, PR a `main` con asgorex de revisor, y el PDF final de la sección 8.
