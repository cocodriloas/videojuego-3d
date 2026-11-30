# Casos de prueba — Semana 3

**Proyecto:** Inka Sub: Misión Mar de Grau (videojuego 3D)
**Módulo probado:** Prueba integral del juego (Secciones 1 a 4 y jefe Iceberg de Basura)
**Responsable QA:** Antoni — Probador de calidad
**Periodo:** Semana 3
**Rama / versión:** `main` (versión disponible al momento de la prueba)
**Motor / plataforma:** Unity 6.3 (6000.3.23f1), URP — PC (Windows), ejecución en el Editor de Unity (ventana Game)
**Evidencias:**
- [`Docs/QA/Evidencias/EvC1.mp4`](../Evidencias/EvC1.mp4) — recorrido de las Secciones 1 a 4 (3 min 49 s)
- [`Docs/QA/Evidencias/EvC2.mp4`](../Evidencias/EvC2.mp4) — recorrido hasta el jefe, que es derrotado (2 min 41 s)
- [`Docs/QA/Evidencias/EvC3.mp4`](../Evidencias/EvC3.mp4) — túnel y combate contra el jefe, que termina en derrota (1 min 15 s)

**Reporte asociado:** [`BugsC1.md`](../Reportes-de-bugs/BugsC1.md)

---

## 1. Alcance de la semana 3

Esta semana se hace la prueba integral del juego: se recorren las secciones disponibles y se verifica que las mecánicas, las cámaras, los personajes, los enemigos y las interfaces funcionen en conjunto:

- Recorrido de la partida, controles y cámaras.
- Interacción con los NPC, bacterias y datos científicos.
- Enemigos, oleadas, combate, casco y derrota.
- Pausa y guardado de la partida.
- Jefe Iceberg de Basura.
- Habilidades: dash, disparo doble y escudo.
- Audio y estabilidad.
- Lista de verificación para la validación en WebGL (sección 6).

**Fuera de alcance (se probará en la semana 4):** validación final en el navegador (compilación WebGL) y aprobación de QA.

## 2. Controles del juego

Indicados en el texto que muestra el juego:

| Acción | Control |
|---|---|
| Mover el submarino | `W` `A` `S` `D` |
| Apuntar | Mouse |
| Disparar | Clic izquierdo |
| Recargar | `R` |
| Avanzar / retroceder en el túnel | `Espacio` / `Ctrl` |
| Linterna | `F` |
| Hablar con un NPC | `E` |
| Pausa | `Esc` |
| Dash (se desbloquea con una bacteria) | Clic derecho |
| Disparo doble (se desbloquea con una bacteria) | `K` |

## 3. Criterios de estado

| Estado | Significado |
|---|---|
| ✅ Aprobado | El comportamiento observado coincide con lo esperado. |
| ⚠️ Aprobado con observaciones | Funciona, pero hay un detalle a revisar (ver el reporte). |
| ⏳ Pendiente | No se pudo comprobar con las grabaciones; requiere una prueba dirigida. |
| ❌ Fallido | El comportamiento observado no coincide con lo esperado. |

## 4. Resumen de resultados

| ID | Caso de prueba | Estado |
|---|---|---|
| CP-S3-01 | Recorrido de la partida por secciones | ✅ Aprobado |
| CP-S3-02 | Controles | ✅ Aprobado |
| CP-S3-03 | Cámara de seguimiento (vista lateral y de túnel) | ✅ Aprobado |
| CP-S3-04 | Cámara frente a las paredes del túnel | ❌ Fallido |
| CP-S3-05 | Interacción con NPC | ✅ Aprobado |
| CP-S3-06 | Bacterias, datos científicos y desbloqueo de poderes | ✅ Aprobado |
| CP-S3-07 | Enemigos y oleadas | ✅ Aprobado |
| CP-S3-08 | Munición y recarga | ⚠️ Aprobado con observaciones |
| CP-S3-09 | Casco y daño | ✅ Aprobado |
| CP-S3-10 | Pantalla de derrota | ✅ Aprobado |
| CP-S3-11 | Pausa | ✅ Aprobado |
| CP-S3-12 | Guardado en puntos de control | ✅ Aprobado |
| CP-S3-13 | Recuperación de la partida guardada | ⏳ Pendiente |
| CP-S3-14 | Jefe Iceberg de Basura | ✅ Aprobado |
| CP-S3-15 | Dash | ⏳ Pendiente |
| CP-S3-16 | Disparo doble | ⏳ Pendiente |
| CP-S3-17 | Escudo | ⏳ Pendiente |
| CP-S3-18 | Audio | ⚠️ Aprobado con observaciones |
| CP-S3-19 | Estabilidad durante la sesión | ⚠️ Aprobado con observaciones |

**Totales:** 19 casos — 11 aprobados, 3 aprobados con observaciones, 1 fallido, 4 pendientes.

---

## 5. Detalle de los casos

### CP-S3-01 — Recorrido de la partida por secciones
- **Precondición:** partida nueva.
- **Pasos:** avanzar por las secciones hasta el jefe, eliminando las oleadas de enemigos.
- **Resultado esperado:** cada sección se inicia con su título, se limpia por oleadas y permite avanzar.
- **Resultado obtenido:** se recorren las Secciones 1 a 4 y se llega al jefe. Aparecen los títulos "SECCIÓN 3 · LOS PASILLOS DE…" y "SECCIÓN 4 · LA ANTESALA DE LA PLASTISFERA" (EvC1 1:54 y 3:06; EvC2 1:18 y 2:21). Al inicio una compuerta cerrada muestra "La compuerta está cerrada" (EvC1 0:00) y, al terminar las oleadas, aparece "¡ZONA DESPEJADA!" (EvC1 1:27, 2:30, 2:57).
- **Estado:** ✅ Aprobado

### CP-S3-02 — Controles
- **Precondición:** partida en ejecución.
- **Pasos:** mover, apuntar, disparar, recargar, hablar con NPC, avanzar en el túnel y pausar.
- **Resultado esperado:** cada control produce su acción.
- **Resultado obtenido:** el submarino se mueve y apunta con el mouse, dispara, recarga ("Recargando…"), muestra el aviso "(E) Hablar" junto a los NPC, avanza por el túnel con la cámara detrás y abre la pausa. La linterna permanece encendida.
- **Estado:** ✅ Aprobado

### CP-S3-03 — Cámara de seguimiento (vista lateral y de túnel)
- **Precondición:** partida en ejecución.
- **Pasos:** recorrer una sección abierta y un túnel.
- **Resultado esperado:** la cámara sigue al submarino y cambia de perspectiva al entrar al túnel.
- **Resultado obtenido:** en las secciones la cámara es lateral y en los túneles pasa a una vista desde atrás (EvC1 0:36–1:00 y 3:15–3:48; EvC3 0:00–0:08). El submarino permanece en pantalla y la transición es suave.
- **Estado:** ✅ Aprobado

### CP-S3-04 — Cámara frente a las paredes del túnel
- **Precondición:** túnel final de la Sección 4.
- **Pasos:** avanzar por el pasillo y pasar bajo el dintel de plástico antes del punto de control.
- **Resultado esperado:** la cámara no atraviesa las paredes y el submarino se mantiene visible.
- **Resultado obtenido:** la cámara entra en la pared de plástico y la pantalla muestra solo su textura durante aproximadamente un segundo. El submarino desaparece de la vista (EvC1 ≈3:33).
- **Estado:** ❌ Fallido → ver `BUG-S3-01`.

### CP-S3-05 — Interacción con NPC
- **Precondición:** NPC cercano al submarino.
- **Pasos:** acercarse al NPC y pulsar `E`.
- **Resultado esperado:** se abre el cuadro de diálogo con el nombre y retrato del personaje, y se puede cerrar con `E`.
- **Resultado obtenido:** funcionan los diálogos de Tortuga Verde (EvC1 0:18), Pingüino de Humboldt (EvC1 1:51), Lobo Marino (EvC1 2:36) y Mero (EvC1 3:09). El texto aparece letra por letra y el cuadro indica "(E) continuar" o "(E) salir". La Tortuga Verde también explica los controles al inicio (EvC2 0:00).
- **Estado:** ✅ Aprobado

### CP-S3-06 — Bacterias, datos científicos y desbloqueo de poderes
- **Precondición:** bacteria Ideonella visible.
- **Pasos:** recoger las bacterias.
- **Resultado esperado:** se muestra un dato científico, se actualiza el contador de bacterias (n/6) y se desbloquean los poderes.
- **Resultado obtenido:** al recoger las bacterias aparece un panel "DATO CIENTÍFICO · n de 6". La segunda ficha indica "¡DASH DESBLOQUEADO! (clic derecho)" (EvC1 ≈0:24) y la tercera "¡DISPARO DOBLE DESBLOQUEADO! (tecla K)" (EvC1 ≈0:48). El panel se muestra a un lado y el juego sigue en marcha.
- **Estado:** ✅ Aprobado
- **Nota:** en la semana 2 solo aparecía el mensaje "Bacteria Ideonella recogida"; ahora ya se muestra la ficha y el desbloqueo.

### CP-S3-07 — Enemigos y oleadas
- **Precondición:** zona con enemigos.
- **Pasos:** entrar en la zona y eliminar a los enemigos.
- **Resultado esperado:** los enemigos aparecen por oleadas y, al eliminarlos, la zona se despeja.
- **Resultado obtenido:** se muestran "OLEADA 1 / 2" y "OLEADA 2 / 2", los enemigos son eliminados y aparece "¡ZONA DESPEJADA!" (EvC1 1:09–1:27, 2:00–2:30 y 2:39–2:57).
- **Estado:** ✅ Aprobado

### CP-S3-08 — Munición y recarga
- **Precondición:** partida en ejecución.
- **Pasos:** disparar hasta gastar munición y recargar con `R`.
- **Resultado esperado:** el contador baja al disparar y vuelve al máximo al recargar.
- **Resultado obtenido:** el contador baja al disparar y se muestra "Recargando…" mientras se recarga. Durante el combate con el jefe, el contador muestra la palabra "MAX" mientras se siguen disparando proyectiles (EvC2 2:34–2:38; EvC3 0:20).
- **Estado:** ⚠️ Aprobado con observaciones → ver `OBS-S3-03`.

### CP-S3-09 — Casco y daño
- **Precondición:** enemigos o proyectiles que dañen al submarino.
- **Pasos:** recibir impactos.
- **Resultado esperado:** el casco baja y la pantalla señala el daño.
- **Resultado obtenido:** el casco baja de a segmentos y la pantalla se tiñe de rojo al recibir un impacto (EvC3 0:27). Durante el recorrido se ve el casco en rojo cuando queda poca vida (EvC1 2:30).
- **Estado:** ✅ Aprobado

### CP-S3-10 — Pantalla de derrota
- **Precondición:** casco en 0.
- **Pasos:** dejar que el casco llegue a 0.
- **Resultado esperado:** el juego avisa de la derrota y ofrece opciones.
- **Resultado obtenido:** al llegar el casco a 0 aparece "¡EL INKA SUB SE HUNDIÓ!" con un dato ("¿Sabías qué…? Los microplásticos ya se encuentran en peces, aves y hasta en el agua que bebemos") y tres botones: "Continuar desde el cangrejo", "Empezar desde el inicio" y "Menú principal" (EvC3 ≈1:11–1:15).
- **Estado:** ✅ Aprobado
- **Nota:** en la semana 2 el casco en 0 hacía reaparecer al submarino sin aviso; esto ya está corregido.

### CP-S3-11 — Pausa
- **Precondición:** partida en ejecución.
- **Pasos:** pulsar `Esc` y luego continuar.
- **Resultado esperado:** el juego se detiene y muestra el menú de pausa; al continuar, se reanuda.
- **Resultado obtenido:** aparece el menú "PAUSA" con "Continuar", "Empezar desde el inicio", "Menú principal" y un control de volumen (EvC1 0:09). A los pocos segundos el juego sigue su curso (EvC1 0:12).
- **Estado:** ✅ Aprobado
- **Nota:** no se usaron los botones "Empezar desde el inicio" ni "Menú principal".

### CP-S3-12 — Guardado en puntos de control
- **Precondición:** pasar por un punto de control.
- **Pasos:** avanzar hasta un punto de control.
- **Resultado esperado:** el juego avisa de que la partida se guardó.
- **Resultado obtenido:** aparece "¡PUNTO DE CONTROL! Partida guardada" tres veces en cada recorrido (EvC1 1:06, 1:51 y 3:33; EvC2 1:12, 1:54 y 2:27).
- **Estado:** ✅ Aprobado

### CP-S3-13 — Recuperación de la partida guardada
- **Precondición:** al menos un punto de control guardado y casco en 0.
- **Pasos:** en la pantalla de derrota, pulsar "Continuar desde el cangrejo".
- **Resultado esperado:** la partida se reanuda en el último punto de control, con el progreso guardado.
- **Resultado obtenido:** no se pudo evaluar. En EvC3 el cursor queda sobre "Menú principal" y la grabación termina sin pulsar ningún botón.
- **Estado:** ⏳ Pendiente (prueba dirigida).

### CP-S3-14 — Jefe Iceberg de Basura
- **Precondición:** sala del jefe accesible.
- **Pasos:** combatir al jefe y recorrer sus fases.
- **Resultado esperado:** el jefe muestra su barra de vida, cambia de fase, ataca y puede ser derrotado.
- **Resultado obtenido:** aparece "¡EL ICEBERG DE BASURA! Dispara a sus ojos rojos" y su barra de vida con "FASE 1 / 3". El jefe lanza esferas rojas, un tentáculo morado y escombros, y pasa a "FASE 2 / 3" con el aviso "Se está agrietando" (EvC3 0:54). En EvC2 se muestran "¡FASE 2!", "¡FASE FINAL!" y "¡ICEBERG DE BASURA DERROTADO!" (2:36–2:39).
- **Estado:** ✅ Aprobado
- **Nota:** la duración del combate es muy distinta entre grabaciones (ver `OBS-S3-01`).

### CP-S3-15 — Dash
- **Precondición:** dash desbloqueado (bacteria 2 de 6).
- **Pasos:** pulsar clic derecho durante el movimiento.
- **Resultado esperado:** el submarino se impulsa y el ícono "Clic der." del HUD refleja el uso.
- **Resultado obtenido:** el ícono "Clic der." aparece en el HUD y se ve un arco de burbujas alrededor del submarino (EvC1 2:11–2:12; EvC2 0:42, 1:48). La grabación no permite confirmar que sea el dash, ni medir su alcance o su tiempo de recarga.
- **Estado:** ⏳ Pendiente (prueba dirigida).

### CP-S3-16 — Disparo doble
- **Precondición:** disparo doble desbloqueado (bacteria 3 de 6).
- **Pasos:** pulsar `K` y disparar.
- **Resultado esperado:** cada disparo sale por los dos cañones inferiores.
- **Resultado obtenido:** el desbloqueo se anuncia en pantalla, pero no se ve que se active con `K` ni dos proyectiles lineales.
- **Estado:** ⏳ Pendiente (prueba dirigida).

### CP-S3-17 — Escudo
- **Precondición:** escudo disponible.
- **Pasos:** activar el escudo y recibir un impacto.
- **Resultado esperado:** el escudo absorbe el daño y el casco no baja.
- **Resultado obtenido:** no se identifica el escudo en las grabaciones. Un cuarto ícono del HUD, con un porcentaje, queda cortado por el borde derecho de la ventana.
- **Estado:** ⏳ Pendiente (prueba dirigida).

### CP-S3-18 — Audio
- **Precondición:** grabaciones con audio.
- **Pasos:** medir el nivel de volumen de cada grabación.
- **Resultado esperado:** audio presente durante toda la partida, sin saturación y con un volumen parecido entre grabaciones.
- **Resultado obtenido:** hay audio durante todo el recorrido, sin silencios largos ni saturación (el nivel máximo no supera −12,9 dB). El volumen medio es bajo y varía entre grabaciones: −29,6 LUFS (EvC1), −23,3 LUFS (EvC2) y −26,5 LUFS (EvC3). Esta prueba es una medición de las grabaciones, no una escucha detallada del mezclado.
- **Estado:** ⚠️ Aprobado con observaciones → ver `OBS-S3-04`.

### CP-S3-19 — Estabilidad durante la sesión
- **Precondición:** partida en ejecución durante varios minutos.
- **Pasos:** jugar de forma continua.
- **Resultado esperado:** sin cierres, congelamientos ni errores visibles.
- **Resultado obtenido:** las tres sesiones (3 min 49 s, 2 min 41 s y 1 min 15 s) transcurren sin cierres ni congelamientos visibles. La consola de Unity no aparece en los videos, por lo que no se pueden confirmar errores ni advertencias internas.
- **Estado:** ⚠️ Aprobado con observaciones → ver la sección de limitaciones en `BugsC1.md`.

---

## 6. Lista de verificación para la validación en WebGL

Para ejecutar en la semana 4 sobre la compilación en el navegador:

- [ ] El juego carga e inicia sin errores en el navegador.
- [ ] El menú principal funciona (iniciar partida y salir).
- [ ] Los controles del submarino responden (WASD, mouse, disparo, recarga, linterna).
- [ ] Las cámaras cambian bien entre secciones y túneles, y no atraviesan paredes (`BUG-S3-01`).
- [ ] Los NPC y las bacterias muestran sus diálogos y fichas.
- [ ] Los disparos, el dash, el disparo doble y el escudo funcionan.
- [ ] Las oleadas, los enemigos y el casco funcionan.
- [ ] La pausa y el guardado funcionan, y "Continuar desde el cangrejo" recupera la partida.
- [ ] El combate contra el jefe Iceberg de Basura funciona de principio a fin.
- [ ] El audio se oye y no se distorsiona.
- [ ] No hay errores de carga ni caídas de rendimiento.

## 7. Conclusión

En la semana 3 el juego completo funciona de principio a fin: las secciones, las oleadas, los NPC, las bacterias con sus fichas, el casco, la pantalla de derrota, la pausa, el guardado por puntos de control y el combate con el jefe. Se detectó un fallo de cámara en el túnel de la Sección 4 (`BUG-S3-01`). Quedan pendientes la recuperación de la partida guardada, el dash, el disparo doble y el escudo, que requieren una prueba dirigida, y la validación en WebGL de la semana 4. Los detalles están en el reporte asociado.
