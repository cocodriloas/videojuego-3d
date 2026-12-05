# Reporte de bugs — Semana 4 (prueba final)

**Proyecto:** Inka Sub: Misión Mar de Grau (videojuego 3D)
**Módulo probado:** Versión final del juego, de principio a fin (menú, secciones, túnel, jefe, victoria)
**Responsable QA:** Antoni — Probador de calidad
**Periodo:** Semana 4
**Rama / versión:** `main` (versión final disponible al momento de la prueba)
**Motor / plataforma:** Unity 6.3 (6000.3.23f1), URP — PC (Windows), ejecución a pantalla completa (1920×1080)
**Evidencia:** [`Docs/QA/Evidencias/EvFinal.mp4`](../Evidencias/EvFinal.mp4) (7 min 39 s)
**Casos de prueba asociados:** [`PruebasD1.md`](../Casos-de-prueba/PruebasD1.md)
**Informe final:** [`RESULTADO-FINAL-QA.md`](../RESULTADO-FINAL-QA.md)

---

## 1. Resumen

| Concepto | Cantidad |
|---|---|
| Bugs nuevos confirmados | **0** |
| Bugs críticos o de severidad alta | **0** |
| Bugs anteriores verificados como corregidos | **1** (`BUG-S3-01`) |
| Observaciones nuevas | **2** (1 de severidad media, 1 de severidad baja) |
| Casos de prueba ejecutados | 21 (18 aprobados, 1 aprobado con observaciones, 2 pendientes) |

**Resultado de la semana:** la partida se completa de principio a fin sin errores. No se detectaron bugs nuevos y el fallo de cámara de la semana 3 ya no se repite. Falta confirmar la ejecución en el navegador (WebGL) y la pausa en la versión final.

## 2. Escala de severidad

| Severidad | Descripción |
|---|---|
| Crítica | Cierra el juego o impide continuar la partida. |
| Alta | Una mecánica principal no funciona. |
| Media | Una mecánica funciona con fallas que afectan la experiencia. |
| Baja | Detalle visual o de comportamiento sin impacto en el juego. |

## 3. Bugs confirmados

No se confirmaron bugs nuevos en la semana 4.

### Verificación de bugs anteriores

| ID | Descripción | Resultado en la semana 4 |
|---|---|---|
| BUG-S3-01 | La cámara atraviesa la pared de plástico del túnel de la Sección 4 | **Corregido.** En `EvFinal.mp4` (4:15–4:19) el submarino pasa bajo el mismo dintel y por el mismo punto de control sin que la cámara atraviese la pared. |

## 4. Observaciones nuevas

### OBS-S4-01 — No se puede confirmar la ejecución desde el navegador (WebGL)
- **Tipo:** cobertura de pruebas / entrega
- **Severidad:** Media
- **Estado:** Abierta
- **Evidencia:** `EvFinal.mp4` (todo el video)
- **Descripción:** el video muestra el juego a pantalla completa, sin la barra de direcciones ni ninguna ventana del navegador. No se puede asegurar que corresponda a la compilación WebGL, que es la versión que se debe entregar y aprobar.
- **Resultado esperado:** evidencia de que el juego carga e inicia en un navegador y de que sus mecánicas funcionan igual que en Unity.
- **Resultado obtenido:** sin evidencia del navegador.
- **Acción solicitada:** grabar una partida corta en el navegador con la pestaña visible (carga, menú, un disparo, una habilidad y el jefe), y revisar la consola del navegador.

### OBS-S4-02 — La pausa, la consola y la fluidez no se pueden verificar en la versión final
- **Tipo:** cobertura de pruebas
- **Severidad:** Baja
- **Estado:** Abierta
- **Evidencia:** `EvFinal.mp4` (todo el video)
- **Descripción:** en el video final no se abre el menú de pausa (`Esc`) ni las pantallas "Controles", "Opciones" y "Créditos" del menú. Tampoco aparece la consola ni un contador de FPS, por lo que no se pueden confirmar errores internos ni los cuadros por segundo.
- **Nota:** la pausa se aprobó en la semana 3 con una versión anterior (`CP-S3-11`).
- **Acción solicitada:** en la grabación del navegador, abrir también la pausa y las pantallas del menú, y mostrar la consola.

## 5. Seguimiento de observaciones anteriores

| ID | Tema | Resultado en la semana 4 |
|---|---|---|
| OBS-S1-01 | Borde del plano del suelo visible (escena de prueba) | **Cerrada.** La escena de prueba fue reemplazada por el nivel final. |
| OBS-S1-02 | Esferas rojas sin identificar (escena de prueba) | **Cerrada.** La escena de prueba fue reemplazada por el nivel final. |
| OBS-S1-03 | Consola de Unity y rendimiento sin verificar | **Sigue abierta** (ver `OBS-S4-02`). |
| OBS-S2-01 | Sin aviso al llegar el casco a 0 | **Cerrada** en la semana 3. En la semana 4 se confirma la pantalla de derrota y la reanudación (`CP-S4-14`). |
| OBS-S2-02 / OBS-S3-03 | Significado de "MAX" en el contador de munición | **Sigue abierta.** El texto se muestra bajo el ícono de munición durante el jefe (4:30, 5:00 y 6:40) y no está documentado. |
| OBS-S2-03 | La bacteria no mostraba ficha científica | **Cerrada.** Cada bacteria muestra su ficha y una mejora. |
| OBS-S2-04 / OBS-S2-05 | Columna que tapa al submarino y franjas en una pared oscura | Sin evidencia: no se repiten en la versión final. |
| OBS-S3-01 | La dificultad del jefe era muy distinta entre grabaciones | **Cerrada.** El Leviatán de Basura exige más de un minuto por intento (80 s en la derrota y 70 s en la victoria), un nivel coherente para un jefe final. |
| OBS-S3-02 | Grabaciones de versiones distintas | **Sigue abierta** hasta registrar el commit de la versión entregada. |
| OBS-S3-04 | Volumen general bajo y variable | **Cerrada.** El audio de la versión final mide −22,7 LUFS, sin saturación. |

## 6. Limitaciones de la grabación

- El archivo original `EvFinal.mp4` pesa unos 511 MB, por lo que se sube comprimido para no agotar la cuota de Git LFS. La duración y el contenido son los mismos.
- El video no muestra el navegador ni la consola de Unity.
- El audio se evaluó midiendo el nivel de la grabación, no con una escucha detallada.

## 7. Pruebas pendientes

| ID | Punto pendiente | Motivo |
|---|---|---|
| CP-S4-13 | Pausa en la versión final | No aparece en el video final. |
| CP-S4-21 | Ejecución desde el navegador (WebGL) | El video no muestra el navegador. |
| CP-S1-10 | Colisiones del submarino con obstáculos | Nunca se hizo una prueba dirigida; en las grabaciones el submarino no atraviesa paredes ni objetos. |

## 8. Recomendaciones

1. Grabar una prueba corta en el navegador con la pestaña visible, la consola abierta y la pausa (`OBS-S4-01` y `OBS-S4-02`).
2. Registrar el commit de la versión final entregada y confirmar que es la aprobada (`OBS-S3-02`).
3. Documentar el significado de "MAX" en el contador de munición (`OBS-S3-03`).
4. Cerrar `BUG-S3-01` en GitHub Issues, enlazando `EvFinal.mp4` (4:15–4:19) como prueba de la corrección.
5. Hacer una prueba dirigida de colisiones del submarino si queda tiempo antes de la entrega.
