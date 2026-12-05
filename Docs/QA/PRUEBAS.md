# PRUEBAS — Resumen consolidado de QA

**Proyecto:** Inka Sub: Misión Mar de Grau (videojuego 3D)
**Responsable QA:** Antoni — Probador de calidad
**Motor / plataforma:** Unity 6.3 (6000.3.23f1), URP — PC (Windows)
**Última actualización:** semana 4 (prueba final)
**Veredicto final:** ✅ Aprobado con observaciones — ver [`RESULTADO-FINAL-QA.md`](RESULTADO-FINAL-QA.md)

El detalle de cada caso, bug y observación está en los archivos de `Casos-de-prueba/` y `Reportes-de-bugs/`. Este documento resume el avance.

## 1. Resultados por semana

| Semana | Casos | ✅ Aprobados | ⚠️ Con observaciones | ❌ Fallidos | ⏳ Pendientes | Bugs confirmados | Observaciones nuevas |
|---|---|---|---|---|---|---|---|
| 1 | 11 | 7 | 2 | 0 | 2 | 0 | 3 |
| 2 | 13 | 5 | 3 | 0 | 5 | 0 | 5 |
| 3 | 19 | 11 | 3 | 1 | 4 | 1 | 4 |
| 4 | 21 | 18 | 1 | 0 | 2 | 0 | 2 |

## 2. Bugs confirmados

| ID | Descripción | Severidad | Estado | Detalle |
|---|---|---|---|---|
| BUG-S3-01 | La cámara atraviesa la pared de plástico del túnel de la Sección 4 | Media | **Corregido** (verificado en la semana 4) | [`BugsC1.md`](Reportes-de-bugs/BugsC1.md), [`BugsD1.md`](Reportes-de-bugs/BugsD1.md) |

## 3. Observaciones vigentes

| ID | Tema | Severidad | Estado |
|---|---|---|---|
| OBS-S4-01 | No se puede confirmar la ejecución desde el navegador (WebGL) | Media | Abierta |
| OBS-S4-02 | La pausa, la consola y la fluidez no se verifican en la versión final | Baja | Abierta |
| OBS-S3-02 | Falta registrar el commit de la versión final entregada | Baja | Abierta |
| OBS-S3-03 | El significado de "MAX" en el contador de munición no está documentado | Baja | Abierta |
| OBS-S1-03 | Consola de Unity y rendimiento sin verificar | Baja | Abierta (se sigue en `OBS-S4-02`) |

### Observaciones cerradas

| ID | Tema | Cómo se resolvió |
|---|---|---|
| OBS-S1-01, OBS-S1-02 | Borde del suelo y esferas rojas de la escena de prueba | La escena de prueba fue reemplazada por el nivel final. |
| OBS-S2-01 | Sin aviso al llegar el casco a 0 | Aparece la pantalla "¡EL INKA SUB SE HUNDIÓ!" (semana 3) y se confirma en la semana 4. |
| OBS-S2-03 | La bacteria no mostraba ficha científica | Cada bacteria muestra su ficha y una mejora. |
| OBS-S3-01 | Dificultad del jefe distinta entre grabaciones | El Leviatán de Basura exige más de un minuto por intento (semana 4). |
| OBS-S3-04 | Volumen general bajo y variable | El audio final mide −22,7 LUFS, sin saturación. |

Las observaciones `OBS-S2-04` y `OBS-S2-05` no se repiten en las grabaciones posteriores, por lo que quedan sin evidencia.

## 4. Pruebas pendientes

| Prueba | Origen | Estado |
|---|---|---|
| Ejecución desde el navegador (WebGL) | `CP-S4-21` | Pendiente: grabar con el navegador visible |
| Pausa en la versión final | `CP-S4-13` | Pendiente: no aparece en el video final |
| Colisiones del submarino con obstáculos | `CP-S1-10` | Pendiente de prueba dirigida |

### Pruebas pendientes que ya quedaron cubiertas

| Prueba | Origen | Cubierta en |
|---|---|---|
| Sistema de vida y daño | `CP-S1-11` | `CP-S2-03`, `CP-S3-09` y `CP-S4-11` |
| Disparo al enemigo | `CP-S2-06` | `CP-S3-07` y `CP-S4-10` |
| Jefe (fases y ataques) | `CP-S2-13` | `CP-S3-14` y `CP-S4-15` (nuevo jefe Leviatán de Basura) |
| Recuperación de la partida guardada | `CP-S3-13` | `CP-S4-14` |
| Dash | `CP-S2-11`, `CP-S3-15` | `CP-S4-07` |
| Disparo doble | `CP-S2-09`, `CP-S3-16` | `CP-S4-08` |
| Escudo | `CP-S2-12`, `CP-S3-17` | `CP-S4-09` |

## 5. Estado general

- **Semana 1:** el prototipo cumple movimiento, disparo, munición y cámara de seguimiento.
- **Semana 2:** la Sección 1 ya usa los modelos 3D del juego, con casco, daño, enemigo y bacterias funcionando.
- **Semana 3:** el juego se recorre completo hasta el jefe, con pausa y guardado por puntos de control. Se detectó un bug de cámara en un túnel.
- **Semana 4:** la versión final se completa de principio a fin, con el nuevo jefe Leviatán de Basura, derrota con reanudación y victoria. El bug de cámara quedó corregido.
- **Pendiente para cerrar la entrega:** grabar la prueba en el navegador (WebGL), comprobar la pausa y registrar el commit de la versión final.
