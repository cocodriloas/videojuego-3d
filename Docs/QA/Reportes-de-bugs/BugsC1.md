# Reporte de bugs — Semana 3

**Proyecto:** Inka Sub: Misión Mar de Grau (videojuego 3D)
**Módulo probado:** Prueba integral del juego (Secciones 1 a 4 y jefe Iceberg de Basura)
**Responsable QA:** Antoni — Probador de calidad
**Periodo:** Semana 3
**Rama / versión:** `main` (versión disponible al momento de la prueba)
**Motor / plataforma:** Unity 6.3 (6000.3.23f1), URP — PC (Windows), ejecución en el Editor de Unity (ventana Game)
**Evidencias:**
- [`Docs/QA/Evidencias/EvC1.mp4`](../Evidencias/EvC1.mp4) (3 min 49 s)
- [`Docs/QA/Evidencias/EvC2.mp4`](../Evidencias/EvC2.mp4) (2 min 41 s)
- [`Docs/QA/Evidencias/EvC3.mp4`](../Evidencias/EvC3.mp4) (1 min 15 s)

**Casos de prueba asociados:** [`PruebasC1.md`](../Casos-de-prueba/PruebasC1.md)

---

## 1. Resumen

| Concepto | Cantidad |
|---|---|
| Bugs confirmados | **1** (severidad media) |
| Bugs críticos o de severidad alta | **0** |
| Observaciones (a confirmar o dar seguimiento) | **4** (2 de severidad media, 2 de severidad baja) |
| Casos de prueba ejecutados | 19 (11 aprobados, 3 aprobados con observaciones, 1 fallido, 4 pendientes) |

**Resultado de la semana:** el juego se puede recorrer completo, de la Sección 1 al jefe, sin errores que bloqueen el avance. Se confirma un fallo de cámara en un túnel y se registran 4 observaciones.

## 2. Escala de severidad

| Severidad | Descripción |
|---|---|
| Crítica | Cierra el juego o impide continuar la partida. |
| Alta | Una mecánica principal no funciona. |
| Media | Una mecánica funciona con fallas que afectan la experiencia. |
| Baja | Detalle visual o de comportamiento sin impacto en el juego. |

## 3. Bugs confirmados

### BUG-S3-01 — La cámara atraviesa la pared de plástico del túnel de la Sección 4
- **Tipo:** cámara / colisiones
- **Severidad:** Media
- **Estado:** Abierto
- **Reproducibilidad:** observado una vez en la grabación; no se repitió.
- **Evidencia:** `EvC1.mp4`, ≈3:31 a ≈3:34
- **Descripción:** al avanzar por el túnel final de la Sección 4, el submarino pasa bajo un dintel con textura de plástico y la cámara entra en esa pared. Durante aproximadamente un segundo la pantalla muestra solo la textura de plástico y el submarino desaparece de la vista. Justo en ese momento se activa el punto de control ("¡PUNTO DE CONTROL! Partida guardada").
- **Pasos para reproducir:**
  1. Llegar a la Sección 4 (La antesala de la Plastisfera) y entrar al túnel final.
  2. Avanzar por el pasillo hasta el tramo con el dintel de plástico, antes del punto de control.
  3. Observar la cámara al pasar bajo el dintel.
- **Resultado esperado:** la cámara se mantiene fuera de las paredes y el submarino sigue visible.
- **Resultado obtenido:** la cámara atraviesa la pared y la pantalla queda cubierta por su textura.
- **Impacto:** el jugador pierde de vista el submarino en un tramo con puntos de control y obstáculos.
- **Sugerencia:** añadir colisión a la cámara de los túneles o ajustar su distancia y su posición en ese tramo.

## 4. Observaciones

### OBS-S3-01 — La dificultad del jefe es muy distinta entre grabaciones
- **Tipo:** balance de dificultad
- **Severidad:** Media
- **Estado:** Abierta (por confirmar con desarrollo)
- **Evidencia:** `EvC2.mp4`, 2:30 a 2:39; `EvC3.mp4`, 0:09 a ≈1:11
- **Descripción:** en EvC2 el jefe pasa de "¡FASE 2!" a "¡FASE FINAL!" y es derrotado en unos 9 segundos desde que aparece. En EvC3 el combate dura más de 60 segundos, el jefe solo llega a la fase 2 de 3 y el submarino se hunde.
- **Resultado esperado:** una dificultad coherente entre intentos con el mismo equipamiento.
- **Resultado obtenido:** una diferencia muy grande de duración y de resultado.
- **Nota:** puede deberse a poderes distintos o a versiones distintas del juego (ver `OBS-S3-02`). EvC2 corresponde a una versión con otro HUD.
- **Acción solicitada:** confirmar los valores de vida y daño del jefe, y repetir la prueba con el mismo equipamiento para medir el balance.

### OBS-S3-02 — Las grabaciones no corresponden a la misma versión del juego
- **Tipo:** documentación de pruebas
- **Severidad:** Baja
- **Estado:** Abierta
- **Evidencia:** `EvC2.mp4` (todo el video) frente a `EvC1.mp4` y `EvC3.mp4`
- **Descripción:** EvC2 muestra el HUD con texto abajo a la izquierda ("Bacterias n / 6", "Casco" y la munición) y compuertas de color ámbar. EvC1 y EvC3 muestran el HUD con íconos redondos arriba a la derecha y compuertas azules.
- **Acción solicitada:** registrar el commit probado en cada grabación y repetir las pruebas dirigidas sobre una sola versión.

### OBS-S3-03 — "MAX" en el contador de munición sigue sin documentarse
- **Tipo:** HUD / funcional
- **Severidad:** Baja
- **Estado:** Abierta (viene de `OBS-S2-02`)
- **Evidencia:** `EvC2.mp4`, 2:34 a 2:38; `EvC3.mp4`, 0:20
- **Descripción:** durante el combate con el jefe el contador muestra "MAX" mientras se siguen disparando proyectiles. No está claro si significa munición llena, munición ilimitada o un poder activo.
- **Acción solicitada:** confirmar el significado de "MAX" y documentarlo en el texto de controles o en el GDD.

### OBS-S3-04 — El volumen general es bajo y varía entre grabaciones
- **Tipo:** audio
- **Severidad:** Baja
- **Estado:** Abierta
- **Evidencia:** `EvC1.mp4`, `EvC2.mp4` y `EvC3.mp4`
- **Descripción:** el audio está presente y sin saturación, pero el volumen medio es bajo (−29,6 LUFS en EvC1, −23,3 LUFS en EvC2 y −26,5 LUFS en EvC3) y varía hasta 6 LU entre grabaciones.
- **Nota:** la medición depende también del nivel de captura de la grabadora, por lo que debe confirmarse escuchando el juego.
- **Acción solicitada:** revisar el volumen general en la mezcla final de efectos sonoros y comparar con una misma configuración de captura.

## 5. Seguimiento de observaciones de la semana 2

| ID | Tema | Resultado en la semana 3 |
|---|---|---|
| OBS-S2-01 | Sin aviso al llegar el casco a 0 | **Resuelta.** Aparece la pantalla "¡EL INKA SUB SE HUNDIÓ!" con tres opciones (EvC3 ≈1:11). |
| OBS-S2-02 | Significado de "MAX" | **Sigue abierta** (ver `OBS-S3-03`). |
| OBS-S2-03 | La bacteria no mostraba ficha científica | **Resuelta en parte.** Ya se muestra la ficha y el desbloqueo de poderes; el juego no se pausa mientras se muestra. |
| OBS-S2-04 | Columna que tapa al submarino | Sin evidencia: no se repite en las grabaciones de esta semana. |
| OBS-S2-05 | Franjas horizontales en una pared oscura | Sin evidencia: no se repite en las grabaciones de esta semana. |

## 6. Limitaciones de las grabaciones

- Las pruebas se ejecutaron en el Editor de Unity, con la ventana Game a escala 0,48×. El borde derecho de la imagen corta el último ícono del HUD, por lo que no se puede identificar (probablemente el escudo). Se recomienda grabar con la ventana Game completa o maximizada.
- La consola de Unity no aparece en los videos, por lo que no se pueden confirmar errores ni advertencias internas.
- La compilación WebGL todavía no se probó. Se evalúa en la semana 4 con la lista de verificación de `PruebasC1.md`.

## 7. Pruebas pendientes

Estos puntos de la semana 3 no se pudieron concluir con las grabaciones y requieren una prueba dirigida:

| ID | Punto pendiente | Motivo |
|---|---|---|
| CP-S3-13 | Recuperación de la partida guardada | En EvC3 no se pulsa ningún botón de la pantalla de derrota. |
| CP-S3-15 | Dash | No se puede confirmar que el efecto observado sea el dash. |
| CP-S3-16 | Disparo doble | Se anuncia el desbloqueo, pero no se ve su uso con `K`. |
| CP-S3-17 | Escudo | No se identifica en las grabaciones. |

## 8. Recomendaciones

1. Registrar `BUG-S3-01` como Issue en GitHub y corregir la colisión de la cámara en el túnel de la Sección 4.
2. Confirmar con desarrollo los valores de dificultad del jefe (`OBS-S3-01`).
3. Anotar el commit probado en cada grabación y mantener la misma versión entre pruebas (`OBS-S3-02`).
4. Documentar el significado de "MAX" (`OBS-S3-03`).
5. Revisar el volumen general en la mezcla final (`OBS-S3-04`).
6. Preparar una grabación dirigida con la ventana Game completa que cubra "Continuar desde el cangrejo", dash, disparo doble y escudo.
7. En la semana 4, ejecutar la lista de verificación en la compilación WebGL, mostrando la consola del navegador.
