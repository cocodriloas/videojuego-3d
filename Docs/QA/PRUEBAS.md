# PRUEBAS — Resumen consolidado de QA

**Proyecto:** Inka Sub: Misión Mar de Grau (videojuego 3D)
**Responsable QA:** Antoni — Probador de calidad
**Motor / plataforma:** Unity 6.3 (6000.3.23f1), URP — PC (Windows)
**Última actualización:** semana 3

El detalle de cada caso, bug y observación está en los archivos de `Casos-de-prueba/` y `Reportes-de-bugs/`. Este documento resume el avance.

## 1. Resultados por semana

| Semana | Casos | ✅ Aprobados | ⚠️ Con observaciones | ❌ Fallidos | ⏳ Pendientes | Bugs confirmados | Observaciones |
|---|---|---|---|---|---|---|---|
| 1 | 11 | 7 | 2 | 0 | 2 | 0 | 3 |
| 2 | 13 | 5 | 3 | 0 | 5 | 0 | 5 |
| 3 | 19 | 11 | 3 | 1 | 4 | 1 | 4 |

## 2. Bugs confirmados

| ID | Descripción | Severidad | Estado | Detalle |
|---|---|---|---|---|
| BUG-S3-01 | La cámara atraviesa la pared de plástico del túnel de la Sección 4 | Media | Abierto | [`BugsC1.md`](Reportes-de-bugs/BugsC1.md) |

## 3. Observaciones vigentes

| ID | Tema | Severidad | Estado |
|---|---|---|---|
| OBS-S1-01 | El borde del plano del suelo es visible desde la cámara (escena de prueba) | Baja | Abierta |
| OBS-S1-02 | Esferas rojas sin identificar en la escena de prueba | Baja | Abierta |
| OBS-S1-03 | Consola de Unity y rendimiento sin verificar | Baja | Abierta |
| OBS-S2-02 | Significado de "MAX" en el contador de munición | Baja | Abierta (se repite como `OBS-S3-03`) |
| OBS-S3-01 | La dificultad del jefe es muy distinta entre grabaciones | Media | Abierta |
| OBS-S3-02 | Las grabaciones no corresponden a la misma versión del juego | Baja | Abierta |
| OBS-S3-03 | "MAX" en el contador de munición sigue sin documentarse | Baja | Abierta |
| OBS-S3-04 | El volumen general es bajo y varía entre grabaciones | Baja | Abierta |

### Observaciones cerradas

| ID | Tema | Cómo se resolvió |
|---|---|---|
| OBS-S2-01 | Sin aviso al llegar el casco a 0 | Aparece la pantalla "¡EL INKA SUB SE HUNDIÓ!" (semana 3). |
| OBS-S2-03 | La bacteria no mostraba ficha científica | Se muestra la ficha y el desbloqueo de poderes (semana 3). El juego no se pausa mientras se muestra. |

Las observaciones `OBS-S2-04` y `OBS-S2-05` no se repiten en las grabaciones de la semana 3, por lo que quedan sin evidencia.

## 4. Pruebas pendientes

| Prueba | Origen | Estado |
|---|---|---|
| Colisiones del submarino con obstáculos | `CP-S1-10` | Pendiente de prueba dirigida |
| Recuperación de la partida guardada ("Continuar desde el cangrejo") | `CP-S3-13` | Pendiente de prueba dirigida |
| Dash | `CP-S2-11`, `CP-S3-15` | Pendiente de prueba dirigida |
| Disparo doble | `CP-S2-09`, `CP-S3-16` | Pendiente de prueba dirigida |
| Escudo | `CP-S2-12`, `CP-S3-17` | Pendiente de prueba dirigida |
| Validación final en el navegador (WebGL) | Semana 4 | Por ejecutar con la lista de verificación de [`PruebasC1.md`](Casos-de-prueba/PruebasC1.md) |

### Pruebas pendientes que ya quedaron cubiertas

| Prueba | Origen | Cubierta en |
|---|---|---|
| Sistema de vida y daño | `CP-S1-11` | `CP-S2-03` y `CP-S3-09` |
| Disparo al enemigo | `CP-S2-06` | `CP-S3-07` (los enemigos de las oleadas son eliminados) |
| Jefe Iceberg (fases, ataques) | `CP-S2-13` | `CP-S3-14` |

## 5. Estado general

- **Semana 1:** el prototipo cumple movimiento, disparo, munición y cámara de seguimiento.
- **Semana 2:** la Sección 1 ya usa los modelos 3D del juego, con casco, daño, enemigo y bacterias funcionando.
- **Semana 3:** el juego se recorre completo hasta el jefe, con pausa y guardado por puntos de control. Hay un bug de cámara en un túnel y quedan pendientes las habilidades especiales.
- **Siguiente paso (semana 4):** corregir `BUG-S3-01`, hacer las pruebas dirigidas pendientes y validar el juego en el navegador (WebGL).
