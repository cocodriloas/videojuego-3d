# Informe final de QA — Inka Sub: Misión Mar de Grau

**Proyecto:** Inka Sub: Misión Mar de Grau (videojuego 3D de la Universidad Continental, ODS 14 · Vida submarina)
**Responsable QA:** Antoni — Probador de calidad
**Fecha de emisión:** 04/12/2026
**Periodo evaluado:** semanas 1 a 4
**Rama probada:** `qa/antoni/tester` (documentación) sobre la versión de `main` disponible en cada semana
**Motor / plataforma:** Unity 6.3 (6000.3.23f1), URP — PC (Windows)

---

## 1. Veredicto

### ✅ APROBADO CON OBSERVACIONES

El juego se completa de principio a fin, con un menú funcional, un nivel de varias secciones, mejoras por bacterias, combate contra el jefe Leviatán de Basura, derrota con reanudación y victoria. No hay bugs abiertos, y ninguna observación impide jugar.

La aprobación queda **sujeta a dos confirmaciones** antes de dar la entrega por cerrada:

1. Ejecutar y grabar el juego desde el navegador (compilación WebGL), que es la versión que se entrega (`OBS-S4-01`).
2. Registrar el commit de la versión final entregada y confirmar que es la aprobada (`OBS-S3-02`).

## 2. Cobertura de pruebas

| Semana | Enfoque | Casos | ✅ Aprobados | ⚠️ Con observaciones | ❌ Fallidos | ⏳ Pendientes |
|---|---|---|---|---|---|---|
| 1 | Prototipo: movimiento, disparo, cámara y escena 3D | 11 | 7 | 2 | 0 | 2 |
| 2 | Sección 1: casco, daño, enemigo, bacterias y túnel | 13 | 5 | 3 | 0 | 5 |
| 3 | Prueba integral: secciones 1 a 4, jefe, pausa y guardado | 19 | 11 | 3 | 1 | 4 |
| 4 | Prueba final: partida completa con el nuevo jefe | 21 | 18 | 1 | 0 | 2 |

Cada caso se evaluó con grabaciones en video: `EvA1`, `EvB1`, `EvB2`, `EvC1`, `EvC2`, `EvC3` y `EvFinal`.

## 3. Funcionalidades validadas en la versión final

| Área | Resultado |
|---|---|
| Menú principal, nueva partida y confirmación | ✅ |
| Controles del submarino y del túnel | ✅ |
| Secciones, túnel y sala del jefe | ✅ |
| Interacción con los animales (NPC) | ✅ |
| Bacterias, fichas científicas y mejoras (casco, cargador, dash, escudo) | ✅ |
| Disparo, munición y recarga | ✅ |
| Dash, disparo doble y escudo | ✅ |
| Enemigos y oleadas | ✅ |
| Casco, daño, derrota y reanudación desde el cangrejo | ✅ |
| Guardado en puntos de control | ✅ |
| Jefe Leviatán de Basura (3 fases) | ✅ |
| Victoria y regreso al menú | ✅ |
| HUD completo | ✅ |
| Audio sin saturación y con nivel adecuado | ✅ |
| Pausa | ⏳ Por comprobar en la versión final |
| Ejecución desde el navegador (WebGL) | ⏳ Por comprobar |

## 4. Historial de bugs

| ID | Descripción | Severidad | Detectado | Estado |
|---|---|---|---|---|
| BUG-S3-01 | La cámara atraviesa la pared de plástico del túnel de la Sección 4 | Media | Semana 3 (`EvC1`) | **Corregido.** Verificado en la semana 4 (`EvFinal`, 4:15–4:19). |

En total se confirmó 1 bug a lo largo del proyecto, de severidad media, y está corregido.

## 5. Observaciones abiertas

| ID | Tema | Severidad |
|---|---|---|
| OBS-S4-01 | No se puede confirmar la ejecución desde el navegador (WebGL) | Media |
| OBS-S4-02 | La pausa, la consola y la fluidez no se verifican en la versión final | Baja |
| OBS-S3-02 | Falta registrar el commit de la versión final entregada | Baja |
| OBS-S3-03 | El significado de "MAX" en el contador de munición no está documentado | Baja |

Las observaciones restantes de las semanas 1 a 3 quedaron cerradas o sin evidencia; el detalle está en `Reportes-de-bugs/BugsD1.md`.

## 6. Pruebas pendientes

| Prueba | Motivo |
|---|---|
| Ejecución desde el navegador (WebGL) | El video final no muestra el navegador. |
| Pausa en la versión final | No aparece en el video final (aprobada en la semana 3 con una versión anterior). |
| Colisiones del submarino con obstáculos | Sin prueba dirigida; en las grabaciones no se observan fallos. |

## 7. Evolución del proyecto

- **Semana 1:** escena de prueba con formas básicas, y movimiento, disparo y cámara funcionando.
- **Semana 2:** primera sección con los modelos 3D del juego, con casco, daño, enemigo y bacterias.
- **Semana 3:** juego completo recorrible, con pausa, guardado, NPC, fichas científicas y jefe Iceberg de Basura.
- **Semana 4:** versión final con mejoras por bacterias (casco, cargador, dash y escudo con niveles), nuevo jefe Leviatán de Basura, pantalla de victoria y menú completo.

## 8. Recomendaciones finales

1. Grabar una prueba corta en el navegador (carga, menú, un disparo, una habilidad, pausa y el jefe), con la consola abierta.
2. Anotar el commit de la versión entregada en el README del repositorio.
3. Documentar el significado de "MAX" en el texto de controles o en el GDD.
4. Cerrar `BUG-S3-01` en GitHub Issues con el video como prueba.
5. Si queda tiempo, hacer una prueba dirigida de colisiones del submarino.

## 9. Documentos relacionados

- Casos de prueba: [`PruebasA1`](Casos-de-prueba/PruebasA1.md), [`PruebasB1`](Casos-de-prueba/PruebasB1.md), [`PruebasC1`](Casos-de-prueba/PruebasC1.md), [`PruebasD1`](Casos-de-prueba/PruebasD1.md)
- Reportes de bugs: [`BugsA1`](Reportes-de-bugs/BugsA1.md), [`BugsB1`](Reportes-de-bugs/BugsB1.md), [`BugsC1`](Reportes-de-bugs/BugsC1.md), [`BugsD1`](Reportes-de-bugs/BugsD1.md)
- Resumen consolidado: [`PRUEBAS.md`](PRUEBAS.md)
- Índice: [`README.md`](README.md)
