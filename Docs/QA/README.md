# Documentación de QA — Inka Sub: Misión Mar de Grau

Este directorio reúne las pruebas de calidad del videojuego 3D: casos de prueba, reportes de bugs y evidencias en video.
**Responsable QA:** Antoni — Probador de calidad (rama `qa/antoni/tester`).

## Estructura

| Carpeta / archivo | Contenido |
|---|---|
| `Casos-de-prueba/` | Casos de prueba por semana (`PruebasA1`, `PruebasB1`, `PruebasC1`, `PruebasD1`). |
| `Reportes-de-bugs/` | Reportes de bugs y observaciones por semana (`BugsA1`, `BugsB1`, `BugsC1`, `BugsD1`). |
| `Evidencias/` | Videos de las pruebas (`EvA1`, `EvB1`, `EvB2`, `EvC1`, `EvC2`, `EvC3`, `EvFinal`). Se guardan con Git LFS. |
| [`PRUEBAS.md`](PRUEBAS.md) | Resumen consolidado de los resultados de todas las semanas. |
| [`RESULTADO-FINAL-QA.md`](RESULTADO-FINAL-QA.md) | Informe final de QA con el veredicto del proyecto. |

## Índice por semana

| Semana | Enfoque | Casos de prueba | Reporte de bugs | Evidencias |
|---|---|---|---|---|
| 1 | Prototipo: movimiento, disparo, cámara y escena 3D | [`PruebasA1.md`](Casos-de-prueba/PruebasA1.md) | [`BugsA1.md`](Reportes-de-bugs/BugsA1.md) | [`EvA1.mp4`](Evidencias/EvA1.mp4) |
| 2 | Sección 1: casco, daño, enemigo, bacterias y túnel | [`PruebasB1.md`](Casos-de-prueba/PruebasB1.md) | [`BugsB1.md`](Reportes-de-bugs/BugsB1.md) | [`EvB1.mp4`](Evidencias/EvB1.mp4), [`EvB2.mp4`](Evidencias/EvB2.mp4) |
| 3 | Prueba integral: secciones 1 a 4, jefe, pausa y guardado | [`PruebasC1.md`](Casos-de-prueba/PruebasC1.md) | [`BugsC1.md`](Reportes-de-bugs/BugsC1.md) | [`EvC1.mp4`](Evidencias/EvC1.mp4), [`EvC2.mp4`](Evidencias/EvC2.mp4), [`EvC3.mp4`](Evidencias/EvC3.mp4) |
| 4 | Prueba final: partida completa con el jefe Leviatán de Basura | [`PruebasD1.md`](Casos-de-prueba/PruebasD1.md) | [`BugsD1.md`](Reportes-de-bugs/BugsD1.md) | [`EvFinal.mp4`](Evidencias/EvFinal.mp4) |

## Convenciones

- **Casos de prueba:** `CP-S<semana>-<número>`, por ejemplo `CP-S3-04`.
- **Bugs confirmados:** `BUG-S<semana>-<número>`. **Observaciones:** `OBS-S<semana>-<número>`.
- **Estados de un caso:** ✅ Aprobado, ⚠️ Aprobado con observaciones, ⏳ Pendiente, ❌ Fallido.
- **Severidad:** Crítica, Alta, Media o Baja (la escala está en cada reporte).
- **Videos:** se nombran `Ev<semana><número>.mp4`, con semana A, B o C. El video de la prueba final se llama `EvFinal.mp4`. Los videos se suben desde la terminal con Git LFS instalado, porque la web de GitHub no permite subir archivos LFS.
