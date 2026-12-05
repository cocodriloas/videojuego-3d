# Casos de prueba — Semana 4 (prueba final)

**Proyecto:** Inka Sub: Misión Mar de Grau (videojuego 3D)
**Módulo probado:** Versión final del juego, de principio a fin (menú, secciones, túnel, jefe, victoria)
**Responsable QA:** Antoni — Probador de calidad
**Periodo:** Semana 4
**Rama / versión:** `main` (versión final disponible al momento de la prueba)
**Motor / plataforma:** Unity 6.3 (6000.3.23f1), URP — PC (Windows), ejecución a pantalla completa (1920×1080)
**Evidencia:** [`Docs/QA/Evidencias/EvFinal.mp4`](../Evidencias/EvFinal.mp4) — partida completa (7 min 39 s, con audio)
**Reporte asociado:** [`BugsD1.md`](../Reportes-de-bugs/BugsD1.md)
**Informe final:** [`RESULTADO-FINAL-QA.md`](../RESULTADO-FINAL-QA.md)

---

## 1. Alcance de la semana 4

Esta semana se hace la validación definitiva del juego, con una partida completa grabada de principio a fin:

- Menú principal e inicio de una partida nueva.
- Controles, secciones, túnel y sala del jefe.
- Interacción con los animales (NPC), bacterias, fichas científicas y mejoras.
- Disparos y habilidades: dash, disparo doble y escudo.
- Enemigos, casco, derrota, reanudación y victoria.
- Audio, estabilidad y verificación de correcciones anteriores.
- Ejecución desde el navegador (WebGL).

**Cambio de diseño del jefe:** el Iceberg de Basura fue reemplazado por el **Leviatán de Basura**, una criatura de basura con tentáculos parecida a un pulpo. Los casos de esta semana evalúan al nuevo jefe.

## 2. Controles del juego

Indicados en el texto que muestra el juego:

| Acción | Control |
|---|---|
| Mover el submarino | `W` `A` `S` `D` |
| Apuntar | Mouse |
| Disparar | Clic izquierdo |
| Recargar | `R` |
| Túnel: avanzar / retroceder | `W` / `S` (también la rueda del mouse) |
| Túnel: izquierda / derecha | `A` / `D` |
| Subir / bajar | `Q` / `E` |
| Dash | `1` o clic derecho |
| Disparo doble | `2` o `K` |
| Escudo | `3` |
| Linterna | `F` |
| Hablar con un NPC | `E` |
| Pausa | `Esc` |

## 3. Criterios de estado

| Estado | Significado |
|---|---|
| ✅ Aprobado | El comportamiento observado coincide con lo esperado. |
| ⚠️ Aprobado con observaciones | Funciona, pero hay un detalle a revisar (ver el reporte). |
| ⏳ Pendiente | No se pudo comprobar con la grabación; requiere una prueba dirigida. |
| ❌ Fallido | El comportamiento observado no coincide con lo esperado. |

## 4. Resumen de resultados

| ID | Caso de prueba | Estado |
|---|---|---|
| CP-S4-01 | Menú principal e inicio de partida nueva | ✅ Aprobado |
| CP-S4-02 | Controles del submarino | ✅ Aprobado |
| CP-S4-03 | Secciones, túnel y escenarios | ✅ Aprobado |
| CP-S4-04 | Interacción con los animales (NPC) | ✅ Aprobado |
| CP-S4-05 | Bacterias, fichas científicas y mejoras | ✅ Aprobado |
| CP-S4-06 | Disparo y munición | ✅ Aprobado |
| CP-S4-07 | Dash | ✅ Aprobado |
| CP-S4-08 | Disparo doble | ✅ Aprobado |
| CP-S4-09 | Escudo | ✅ Aprobado |
| CP-S4-10 | Enemigos y oleadas | ✅ Aprobado |
| CP-S4-11 | Casco y daño | ✅ Aprobado |
| CP-S4-12 | Guardado en puntos de control | ✅ Aprobado |
| CP-S4-13 | Pausa | ⏳ Pendiente |
| CP-S4-14 | Derrota y reanudación desde el cangrejo | ✅ Aprobado |
| CP-S4-15 | Jefe Leviatán de Basura | ✅ Aprobado |
| CP-S4-16 | Victoria y regreso al menú | ✅ Aprobado |
| CP-S4-17 | HUD | ✅ Aprobado |
| CP-S4-18 | Audio | ✅ Aprobado |
| CP-S4-19 | Cámara en el túnel (verificación de `BUG-S3-01`) | ✅ Aprobado |
| CP-S4-20 | Estabilidad y rendimiento | ⚠️ Aprobado con observaciones |
| CP-S4-21 | Ejecución desde el navegador (WebGL) | ⏳ Pendiente |

**Totales:** 21 casos — 18 aprobados, 1 aprobado con observaciones, 0 fallidos, 2 pendientes.

---

## 5. Detalle de los casos

### CP-S4-01 — Menú principal e inicio de partida nueva
- **Precondición:** juego recién abierto.
- **Pasos:** revisar el menú, pulsar "Nueva partida" y confirmar.
- **Resultado esperado:** el menú ofrece sus opciones y pide confirmación antes de borrar la partida guardada.
- **Resultado obtenido:** el menú muestra "Continuar", "Nueva partida", "Controles", "Opciones" y "Créditos", con los datos de la partida guardada y el pie "ODS 14 · Vida submarina · Universidad Continental" (0:00). Al pulsar "Nueva partida" aparece "¿NUEVA PARTIDA? Se borrará la partida guardada…" con el botón "Sí, empezar" (≈0:01) y comienza el juego.
- **Estado:** ✅ Aprobado
- **Nota:** no se abrieron las pantallas "Controles", "Opciones" ni "Créditos".

### CP-S4-02 — Controles del submarino
- **Precondición:** partida en ejecución.
- **Pasos:** mover, apuntar, disparar, recargar, hablar y usar los controles del túnel.
- **Resultado esperado:** cada control produce su acción.
- **Resultado obtenido:** el submarino se mueve y apunta con el mouse, dispara, recarga ("Recargando…") y la linterna permanece encendida. En el túnel aparece una guía en pantalla con "W/S avanzar/retroceder", "A/D izquierda/derecha", "Q/E subir/bajar" y "RUEDA también avanza" (3:56 y 6:10).
- **Estado:** ✅ Aprobado

### CP-S4-03 — Secciones, túnel y escenarios
- **Precondición:** partida nueva.
- **Pasos:** avanzar por las secciones hasta la sala del jefe.
- **Resultado esperado:** cada zona se muestra completa, con su título, y permite avanzar.
- **Resultado obtenido:** se recorre el nivel, con el título "SECCIÓN 3 · LOS PASILLOS DEL LOBO MARINO" (2:20), el túnel "LA GARGANTA DE LA PLASTISFERA" (3:56), el aviso "¡HACIA LA PLASTISFERA!" (4:20) y la sala del jefe (4:44). Los modelos, las texturas y los materiales se ven completos, sin objetos faltantes.
- **Estado:** ✅ Aprobado

### CP-S4-04 — Interacción con los animales (NPC)
- **Precondición:** NPC cercano al submarino.
- **Pasos:** acercarse y pulsar `E`.
- **Resultado esperado:** se muestra el aviso "(E) Hablar" y se abre el cuadro de diálogo.
- **Resultado obtenido:** aparece "(E) Hablar" junto a los NPC (0:10 y 3:20) y se abre el diálogo del Mero con su retrato (3:50). El texto aparece letra por letra.
- **Estado:** ✅ Aprobado

### CP-S4-05 — Bacterias, fichas científicas y mejoras
- **Precondición:** bacterias Ideonella a la vista.
- **Pasos:** recoger las bacterias.
- **Resultado esperado:** se muestra la ficha científica y se aplica una mejora.
- **Resultado obtenido:** cada bacteria muestra "DATO CIENTÍFICO · n de 7" y una mejora: "NUEVO PODER: DASH" y "DASH REFORZADO" (0:10–0:30), "DISPARO DOBLE DESBLOQUEADO" (0:40), "CASCO REFORZADO +1 de vida (ahora 6)" (2:10), "CARGADOR AMPLIADO: 30 balas por cargar" (2:30), "ESCUDO NIVEL 2" (4:10) y "ESCUDO NIVEL 3: ONDA" (4:40). El juego sigue en marcha mientras se muestra la ficha.
- **Estado:** ✅ Aprobado

### CP-S4-06 — Disparo y munición
- **Precondición:** munición disponible.
- **Pasos:** disparar, vaciar el cargador y recargar.
- **Resultado esperado:** el contador baja al disparar y se llena al recargar.
- **Resultado obtenido:** los proyectiles verdes salen en la dirección apuntada, el contador baja y se muestra "Recargando…" al recargar (1:20–1:50 y durante el jefe). El cargador ampliado se aplica tras la mejora.
- **Estado:** ✅ Aprobado

### CP-S4-07 — Dash
- **Precondición:** dash desbloqueado.
- **Pasos:** usar el dash con `1` o clic derecho.
- **Resultado esperado:** el submarino se impulsa y es inmune durante el impulso.
- **Resultado obtenido:** el poder se presenta con su instrucción ("Tecla 1 o clic derecho… Mientras dura eres INMUNE al daño") y se ve el arco de burbujas del impulso alrededor del submarino (0:20). El ícono del dash aparece en el HUD.
- **Estado:** ✅ Aprobado
- **Nota:** no se midieron el alcance ni el tiempo de recarga.

### CP-S4-08 — Disparo doble
- **Precondición:** disparo doble desbloqueado.
- **Pasos:** activar el disparo doble con `2` o `K` y disparar.
- **Resultado esperado:** cada disparo sale en dos líneas de proyectiles.
- **Resultado obtenido:** tras el aviso "¡DISPARO DOBLE DESBLOQUEADO!" (0:40), durante el combate se ven dos líneas de proyectiles verdes en cada ráfaga (5:00–5:30).
- **Estado:** ✅ Aprobado

### CP-S4-09 — Escudo
- **Precondición:** escudo disponible.
- **Pasos:** activar el escudo con `3`.
- **Resultado esperado:** una burbuja protege al submarino y mejora con los niveles.
- **Resultado obtenido:** se anuncian el nivel 2 ("la burbuja ahora dura 6 segundos y se recarga en 10", 4:10) y el nivel 3 ("ONDA": al terminar, la burbuja estalla y daña a los enemigos, 4:40). La burbuja se ve alrededor del submarino (6:12–6:14, 6:40 y 7:20).
- **Estado:** ✅ Aprobado

### CP-S4-10 — Enemigos y oleadas
- **Precondición:** zona con enemigos.
- **Pasos:** entrar y eliminar a los enemigos.
- **Resultado esperado:** los enemigos aparecen por oleadas y la zona se despeja al eliminarlos.
- **Resultado obtenido:** se muestran "OLEADA 2 / 2" (2:50) y "¡ZONA DESPEJADA!" (3:40), y los enemigos reciben los disparos y son eliminados.
- **Estado:** ✅ Aprobado

### CP-S4-11 — Casco y daño
- **Precondición:** enemigos o proyectiles que dañen al submarino.
- **Pasos:** recibir impactos.
- **Resultado esperado:** el casco baja y la pantalla señala el daño.
- **Resultado obtenido:** el casco se muestra como una fila de submarinos pequeños (6 tras el casco reforzado) y la pantalla se tiñe de rojo al recibir daño (6:03).
- **Estado:** ✅ Aprobado

### CP-S4-12 — Guardado en puntos de control
- **Precondición:** pasar por un punto de control.
- **Pasos:** avanzar hasta un punto de control.
- **Resultado esperado:** el juego avisa de que la partida se guardó.
- **Resultado obtenido:** aparece "¡PUNTO DE CONTROL! Partida guardada" (3:10 y 4:19).
- **Estado:** ✅ Aprobado

### CP-S4-13 — Pausa
- **Precondición:** partida en ejecución.
- **Pasos:** pulsar `Esc`, revisar el menú y continuar.
- **Resultado esperado:** el juego se detiene y muestra el menú de pausa; al continuar, se reanuda.
- **Resultado obtenido:** la pausa no aparece en el video final. En la semana 3 se aprobó con una versión anterior (`CP-S3-11`).
- **Estado:** ⏳ Pendiente (comprobar en la versión final).

### CP-S4-14 — Derrota y reanudación desde el cangrejo
- **Precondición:** casco en 0 y un punto de control guardado.
- **Pasos:** dejar que el casco llegue a 0 y pulsar "Continuar desde el cangrejo".
- **Resultado esperado:** aparece la pantalla de derrota y la partida se reanuda en el último punto de control.
- **Resultado obtenido:** el Leviatán traga al submarino (6:02), el casco se agota y aparece "¡EL INKA SUB SE HUNDIÓ!" con un dato y tres botones (6:08). Al elegir "Continuar desde el cangrejo", la partida se reanuda en el túnel con el escudo activo (6:10–6:15) y el jugador vuelve a enfrentar al jefe (6:20).
- **Estado:** ✅ Aprobado
- **Nota:** esto cierra el caso pendiente `CP-S3-13`.

### CP-S4-15 — Jefe Leviatán de Basura
- **Precondición:** sala del jefe accesible.
- **Pasos:** combatir al jefe y recorrer sus fases hasta derrotarlo.
- **Resultado esperado:** el jefe muestra su barra de vida, cambia de fase, ataca y puede ser derrotado.
- **Resultado obtenido:** aparece "¡EL LEVIATÁN DE BASURA! Dispárale en cualquier parte del cuerpo" y su barra con "FASE 1 / 3" (4:48). Después pasa a "FASE 2 / 3" (≈5:20) y a "¡FASE FINAL! (+2 cascos) Ahora te quiere TRAGAR" (5:52), con el aviso "¡TE ESTÁ TRAGANDO! Nada en contra: ahora recibe DOBLE daño" (6:02). En el segundo intento el jefe se desintegra (7:30). El combate dura unos 80 s en el primer intento y unos 70 s en el segundo.
- **Estado:** ✅ Aprobado

### CP-S4-16 — Victoria y regreso al menú
- **Precondición:** jefe derrotado.
- **Pasos:** esperar la pantalla final y volver al menú.
- **Resultado esperado:** aparece la pantalla de victoria con opciones y se puede volver al menú.
- **Resultado obtenido:** aparece "¡VICTORIA! Salvaste el Mar de Grau" con el mensaje final y los botones "Jugar de nuevo" y "Menú principal" (7:31). El juego regresa al menú principal, que ahora muestra "Jugar", "Controles", "Opciones" y "Créditos" (7:37).
- **Estado:** ✅ Aprobado

### CP-S4-17 — HUD
- **Precondición:** partida en ejecución.
- **Pasos:** revisar el HUD durante la partida.
- **Resultado esperado:** el HUD se muestra completo y refleja el estado del juego.
- **Resultado obtenido:** se ven completos el texto de controles, el casco, los íconos de munición, bacterias, dash, disparo doble y escudo, y la barra del jefe. En la semana 3 el borde derecho cortaba el último ícono; ya no ocurre.
- **Estado:** ✅ Aprobado

### CP-S4-18 — Audio
- **Precondición:** grabación con audio.
- **Pasos:** medir el nivel de volumen de la grabación.
- **Resultado esperado:** audio presente durante toda la partida, sin saturación y con un volumen adecuado.
- **Resultado obtenido:** hay audio durante toda la partida, sin silencios largos ni saturación (nivel máximo −12,7 dB). La sonoridad integrada es de −22,7 LUFS, más alta que en la semana 3 (−29,6, −23,3 y −26,5 LUFS).
- **Estado:** ✅ Aprobado
- **Nota:** es una medición de la grabación, no una escucha detallada del mezclado.

### CP-S4-19 — Cámara en el túnel (verificación de `BUG-S3-01`)
- **Precondición:** túnel final, con el dintel de plástico antes del punto de control.
- **Pasos:** recorrer el túnel y pasar bajo el dintel.
- **Resultado esperado:** la cámara no atraviesa las paredes y el submarino sigue visible.
- **Resultado obtenido:** al pasar bajo el dintel de plástico (4:15–4:18) y por el punto de control (4:19), la cámara se mantiene fuera de la pared y el submarino se ve en todo momento. El fallo de la semana 3 no se repite.
- **Estado:** ✅ Aprobado

### CP-S4-20 — Estabilidad y rendimiento
- **Precondición:** partida completa.
- **Pasos:** jugar de principio a fin.
- **Resultado esperado:** sin cierres, congelamientos ni errores visibles.
- **Resultado obtenido:** los 7 min 39 s transcurren sin cierres ni congelamientos visibles, incluso en el combate con el jefe, con muchos efectos de partículas. No aparece la consola ni un contador de FPS, por lo que no se pueden confirmar errores internos ni los cuadros por segundo.
- **Estado:** ⚠️ Aprobado con observaciones → ver `OBS-S4-02` en `BugsD1.md`.

### CP-S4-21 — Ejecución desde el navegador (WebGL)
- **Precondición:** compilación WebGL entregada.
- **Pasos:** abrir el juego en el navegador y recorrer la lista de verificación de la sección 6.
- **Resultado esperado:** el juego carga e inicia en el navegador y sus mecánicas funcionan igual que en Unity.
- **Resultado obtenido:** el video muestra el juego a pantalla completa, sin la barra de direcciones ni ninguna ventana del navegador. No se puede confirmar que sea la compilación WebGL.
- **Estado:** ⏳ Pendiente (grabar la prueba con el navegador visible).

---

## 6. Lista de verificación final para WebGL

Marcada según lo que muestra el video final. Los puntos sin marcar quedan por confirmar en el navegador:

- [ ] El juego carga e inicia sin errores en el navegador.
- [x] El menú principal funciona (nueva partida y confirmación).
- [x] Los controles del submarino responden (WASD, mouse, disparo, recarga, linterna, túnel).
- [x] Las cámaras cambian bien entre secciones y túneles, y no atraviesan paredes.
- [x] Los NPC y las bacterias muestran sus diálogos y fichas.
- [x] Los disparos, el dash, el disparo doble y el escudo funcionan.
- [x] Las oleadas, los enemigos y el casco funcionan.
- [ ] La pausa funciona.
- [x] El guardado y "Continuar desde el cangrejo" recuperan la partida.
- [x] El combate contra el Leviatán de Basura funciona de principio a fin, con derrota y victoria.
- [x] El audio se oye y no se distorsiona.
- [ ] No hay errores de carga ni caídas de rendimiento en el navegador.

## 7. Conclusión

En la versión final el juego se completa de principio a fin: menú, secciones, túnel, mejoras por bacterias, combate contra el Leviatán de Basura, derrota con reanudación, victoria y regreso al menú. El fallo de cámara de la semana 3 (`BUG-S3-01`) ya no se repite y el audio mejoró. Quedan por confirmar la pausa en la versión final y la ejecución desde el navegador (WebGL). El veredicto completo está en `RESULTADO-FINAL-QA.md`.
