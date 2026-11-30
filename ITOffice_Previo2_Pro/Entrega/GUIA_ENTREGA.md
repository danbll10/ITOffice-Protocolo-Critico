# Guía de cierre del Previo 2

Fuente: PREVIO 2 ENTREGAR.pdf, páginas 1–3 y 21–22. Estado: implementación revisada estáticamente; pruebas reales, capturas y build pendientes. No entregar esta guía como si fuera el informe final.

## Lo que exige la profesora

Cinco productos: informe técnico PDF, evidencias gráficas, video explicativo, build jugable y enlace público a GitHub. La página 1 aclara que no pide el proyecto Unity completo de varios gigas.

El informe debe llevar portada, objetivos, mecánicas, mínimo 10 capturas, matriz P1–P10 diligenciada y conclusiones. El video dura 5–10 minutos, con voz. El ejecutable puede ser Windows/Mac comprimido o WebGL publicado. GitHub debe incluir scripts C#, README y .gitignore de Unity.

Fechas del documento: avance jugable/video del 13 al 18 de octubre de 2026; sustentaciones del 19 al 23. B193: 19 y 21 de octubre. B192: 20 de octubre a las 7:30 a. m. y 12 m. Verifica en Atena el horario y cierre que corresponde a tu grupo.

## Correspondencia con la rúbrica

| Criterio | Peso | Implementación | Evidencia pendiente |
|---|---:|---|---|
| Escenario/personajes | 10% | Tres escenarios 2D, agente, Laura y amenazas | Captura de escena |
| Movimiento | 15% | WASD/flechas, carrera, física y colisiones | P1 en editor y build |
| Interacción | 15% | Dos estaciones educativas por nivel, E e indicador flotante | P2 y P6 |
| Recolección | 15% | Cinco evidencias por nivel; trigger y control de duplicado | P3 y P10 |
| Diálogos | 15% | Laura, avance por E, textos editables en MissionDialogueProfile | P4 y P5 |
| HUD | 10% | Objetivo, contador 0/5, cinco iconos de inventario y estado del jugador | P9 |
| Menú | 10% | Inicio, historia, cuenta regresiva, reintento y regreso al menú | Captura y video |
| Pruebas funcionales | 5% | Matriz preparada en esta carpeta | Ejecutar P1–P10; registrar resultados reales |
| Documentación | 5% | README y esta guía | Informe PDF final con capturas |

Los jefes, armas e historia son ampliaciones. Conserva en la demostración los diálogos y las interacciones educativas: esos puntos tienen peso propio. La animación actual se realiza por código; no debe describirse como clips de Animator. El HUD usa Unity UI Text; el tutorial presenta ejemplos con TextMeshPro. Si la profesora exige esa implementación específica, hay que confirmarlo antes de presentar.

## Capturas recomendadas (12)

1. Menú principal.
2. Historia del primer nivel.
3. Vista general con jugador y HUD inicial 0/5.
4. Jugador contra un muro (acompañar con la prueba o video; una captura sola no prueba el bloqueo).
5. Indicador flotante E al acercarse a Laura.
6. Diálogo educativo de Laura.
7. Primer objeto interactivo con su mensaje.
8. Segundo objeto interactivo con su mensaje.
9. Evidencia recogida y HUD actualizado; para P3 vuelve al lugar vacío.
10. Cinco evidencias y panel de objetivo pedagógico completado.
11. Assets/Resources/MissionDialogueProfile seleccionado en Inspector, con textos editables.
12. Ejecutable independiente funcionando. Opcionales: jefe, armas, final y Console sin errores observados.

Para guardar imágenes del juego: durante Play, usa IT Office > Guardar captura del juego. Se guardan en Entrega/Capturas. Para el Inspector utiliza una captura de Windows. No sustituyas evidencias reales por renders o imágenes promocionales.

## Pruebas obligatorias

Abre PRUEBAS_P1_P10.csv en Excel o un editor. Registra fecha, resultado observado, aprobado/fallido y nombre de evidencia DESPUÉS de ejecutar cada caso. Las verificaciones estáticas no certifican P1–P10.

## Video sugerido (7–9 minutos)

- 0:00–0:45: nombre, problema educativo y objetivos.
- 0:45–1:30: menú, historia y controles.
- 1:30–2:15: movimiento, colisiones y E lejos de objetos.
- 2:15–3:15: diálogo completo con Laura y edición del perfil en Inspector.
- 3:15–4:15: dos objetos educativos.
- 4:15–5:45: cinco evidencias, no duplicación, HUD y mensaje de meta cumplida.
- 5:45–7:00: armas limitadas, jefe y transición.
- 7:00–8:30: reinicio, build independiente, repositorio y conclusión.

## Crear y comprobar el ejecutable

1. Detén Play. Usa IT Office > Crear build Windows. Requiere Windows Build Support instalado para tu editor.
2. Espera el resultado de Console. El archivo debe quedar en Entrega/BuildWindows/ITOffice.exe.
3. Abre el .exe fuera del editor. Comprueba controles, texto, escenas, reinicio y ausencia de errores observados; registra P8.
4. Comprime TODA la carpeta BuildWindows, incluyendo las carpetas de datos y DLL. No envíes solamente el .exe.

## Repositorio

Publica el proyecto con Assets, Packages, ProjectSettings y README. El .gitignore excluye Library, Temp, builds y otros generados. Comprueba que el enlace sea público en una ventana sin sesión. La publicación y el enlace aún no se han realizado desde aquí.

## Cierre

Falta reunir capturas reales, diligenciar pruebas, montar el informe PDF, grabar el video, generar/probar el build y publicar GitHub. Envía las capturas para montar el informe con evidencia verificable. Un ZIP del proyecto fuente no equivale al ZIP ejecutable solicitado.

## Minijuegos de esta versión
Incluye en la descripción de mecánicas: sincronización de red con Espacio; recuperación por secuencias visuales con ratón; inspección de phishing con selección de señales y aislamiento. Añade una captura por reto si quieres ampliar las 12 propuestas. Estos retos complementan las pruebas obligatorias; no reemplazan P1–P10.
