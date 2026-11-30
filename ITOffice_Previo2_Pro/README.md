# Ajuste de portada: composición vertical

Título en dos líneas, subtítulo apilado, botón compacto y columna con márgenes adaptables. El menú usa anclajes relativos al Canvas para evitar el recorte que aparecía al mezclar tamaños de pantalla y UI. En ventanas estrechas centra la columna y oscurece el fondo para facilitar la lectura. Revisión estática y cálculo de márgenes en seis tamaños; falta comprobación visual en Unity.

---
# Portada ilustrada — actualización

El menú incorpora una ilustración generada con IA, título y botón a la izquierda, y movimiento lento del fondo. Arte en Assets/Resources/Art/portada_ia.png. Método: herramienta integrada de generación de imágenes. Prompt documentado en Entrega/PORTADA_IA.md. Guía del video: Entrega/GUION_VIDEO.md. Revisión estática e integridad del paquete; falta comprobar el menú en Unity.

---
# Minijuegos por nivel — actualización actual

1. Red: sincronización con Espacio. Acierta tres veces dentro de la zona verde. Cada fallo resta 25 puntos sin bajar de cero.
2. Servidores: observa y repite con el ratón una secuencia de módulos iluminados. Tres rondas de 3, 4 y 5 pasos. Un error vuelve a mostrar la misma ronda. La secuencia es una clave visual de recuperación, no un orden técnico universal de puesta en marcha.
3. Incidente: inspecciona un correo simulado. Identifica el dominio ajeno al oficial, la presión por urgencia y la solicitud de contraseña/código. Marca las tres señales y pulsa AISLAR Y REPORTAR. No se abre ningún enlace real.

Las terminales siguen exigiendo cinco evidencias y derrotar al jefe. Durante los tres retos se pausan el reloj y el combate. En los niveles 2/3 puedes volver al mapa y reabrir el reto; se reinicia el minijuego sin sumar premios. El premio se concede una sola vez al terminar (500 puntos, menos 25 por error, mínimo 200). El nivel 1 concede 500 al terminar, con descuentos de 25 por fallo durante la prueba.

Comprobaciones pendientes en Unity: tres aciertos del nivel 1; error y repetición en nivel 2; error, selección repetida y tres señales en nivel 3; volver/reabrir; avance solo tras victoria; reloj detenido. Se revisó estáticamente el código y la integridad del ZIP, sin ejecución del editor.

---
# Actualización visual: impactos y HUD

- Al recibir daño: reacción corporal durante 0,48 s (inclinación, compresión y brazos), destello blanco/rojo, número -1 flotante, corazones actualizados y señal roja breve en los bordes. Durante la invulnerabilidad el personaje queda semitransparente por intervalos, sin desaparecer por completo.
- Al bloquear con Q: señal azul; no se pierde un corazón ni aparece -1.
- Nuevo HUD gráfico: siluetas de pistola/escopeta/rifle, tecla 1/2/3, reservas visibles, arma seleccionada resaltada y munición baja en naranja. Escudo y EMP con iconos, cargas y barras de recarga; barra de resistencia Shift.
- Malware con circuitos, acentos de color según velocidad, ojos que se iluminan al perseguir, garras más activas, destello al recibir disparos, color cian con EMP y tres segmentos de vida visibles durante combate.

Verificación: revisión estática de delimitadores, clases e integración; paquete ZIP comprobado. No se ha compilado ni ejecutado esta edición en Unity aquí.

Prueba recomendada: recibir un golpe sin escudo y comprobar que baja exactamente un corazón; bloquear con Q; gastar munición de las tres armas; observar la recarga de Q/F y el estado de un malware con EMP. Comprueba también la legibilidad del HUD en la resolución de entrega.

---
# IT Office — Historia y arsenal: versión actual

Abre en carpeta nueva con Unity 2022.3 y ejecuta OficinaScene.

- Historia: tres páginas ilustradas por nivel con movimiento suave de imágenes. Espacio o botón para avanzar. Después empieza la cuenta regresiva.
- Los enemigos pequeños se activan al terminar los tres segundos, sin la espera adicional anterior.
- Jefes móviles con reactor, alas y anillos, distintos de los enemigos pequeños. Vida: 70/100/140. Rayos con aviso de 0,95 s, ráfagas y ataques adicionales al perder media vida.
- Armas recogibles: pistola (48 balas, daño 2), escopeta (16 disparos de cinco proyectiles), rifle (80 balas, mayor cadencia). Cambia con 1/2/3; ratón para apuntar y clic izquierdo para disparar.
- Dos cajas de munición por nivel; cada una añade 16/5/25 a las reservas respectivas. Munición finita.
- Q consume un escudo; F consume un EMP que causa 8 de daño al jefe cercano. Recoge los poderes del suelo.
- Agente con mochila, cinturón, hombrera e insignia, rostro y animación articulada.
- Cinco evidencias por nivel, 15 total, iconos de inventario y panel de objetivo pedagógico completado. Derrotar al jefe es requisito adicional para calibrar y avanzar.
- Tiempo de niveles: 210/240/270 segundos.

## Entrega
Lee Entrega/GUIA_ENTREGA.md y diligencia Entrega/PRUEBAS_P1_P10.csv tras ejecutar cada prueba. Se añaden opciones IT Office > Guardar captura del juego y Crear build Windows; el build requiere el módulo Windows instalado.

## Validación
Revisión estática y verificación del ZIP. Se realizó una simulación geométrica independiente de 100 repartos por nivel con las cantidades actuales; no equivale a ejecutar Unity. Esta edición no se ha compilado ni ejecutado en Unity aquí. Faltan capturas reales, pruebas, video, build probado, informe final y publicación en GitHub.

---
## Documentación histórica
Las cifras y controles actuales son los descritos arriba.

# Versión actual: combate y tres jefes (18 octubre 2026)

Esta sección reemplaza las instrucciones de combate de las versiones históricas documentadas abajo.

## Abrir
Descomprime en una carpeta NUEVA. Agrega en Unity Hub la carpeta que contiene Assets, Packages y ProjectSettings. Usa Unity 2022.3. No mezcles scripts con versiones anteriores.

## Controles
- WASD / flechas: mover. Shift: correr.
- Recoge PISTOLA cerca del inicio. Ratón: apuntar. Clic izquierdo mantenido: disparar (munición ilimitada, cadencia limitada).
- Recoge escudos: cada objeto da 3 cargas. Q consume una; protección de 1,5 s y enfriamiento de 7,5 s.
- Recoge EMP: cada objeto da 2 cargas. F consume una; aturde enemigos y hace 5 de daño al jefe cercano. Enfriamiento de 8,5 s.
- E: interactuar. Espacio: calibrar la terminal.
Empiezas cada nivel sin equipo: hay una pistola, dos objetos de escudo y dos de EMP por nivel.

## Jefes y avance
| Nivel | Jefe | Vida | Ataque | Tiempo |
|---|---|---:|---|---:|
| 1 | Gusano / Breach | 24 | Abanico dirigido de tres disparos | 180 s |
| 2 | Ransomware / Lockdown | 36 | Cruz giratoria y zona de impacto con aviso | 210 s |
| 3 | Centinela / Rootkit | 52 | Ráfagas circulares; ataques dirigidos y zonas al perder media vida | 240 s |

Los malware comunes tienen 3 de vida y se pueden eliminar. La terminal exige todas las evidencias Y derrotar al jefe del nivel; luego hay que completar la calibración. Las zonas rojas explotan tras 1,35 s: sal del círculo. Cada jefe tiene barra de vida.

## Cambios visuales y mapas
- Malware con ojos angulosos, colmillos, púas y apéndices animados. Jefes con color y tamaño propios.
- Personaje más delgado, cara, manos, auricular y pistola visible al recogerla.
- Evidencias, equipo y enemigos cambian de sitio en cada carga/reintento. Se eligen posiciones libres conectadas con el inicio; el trazado del mapa se conserva.
- Enemigos a un mínimo de seis unidades del inicio, con cinco segundos de espera. Jefes esperan seis segundos de juego activo. Cuenta regresiva inicial de tres segundos.
- Consolas y terminales sólidas; escritorios del último mapa con colisiones y separadores visibles.
- HUD compacto sin rectángulo opaco. Menú completamente opaco con circuitos y animaciones, sin ver el escenario.

## Verificación y prueba pendiente
Revisión estática de delimitadores/nombres de clases. Simulación geométrica independiente: 100 repartos por nivel sin agotar posiciones válidas. Esta simulación aproxima las colisiones; no ejecuta Unity.
No se ha compilado ni ejecutado esta edición en Unity aquí. Prueba: recoger/apuntar/disparar, los tres jefes, colisiones, bloqueo de terminal y posiciones distintas al reintentar.

---
## Documentación histórica de versiones anteriores

# IT Office: Protocolo Crítico

Serious game 2D para el Previo 2 de Desarrollo de Contenido Digital. Mantiene los requisitos del PDF y amplía el prototipo con campaña, enemigos, habilidades defensivas y dificultad progresiva. Preparado para Unity 2022.3.62f3.

## Abrir y jugar

1. Descomprime el ZIP en una carpeta nueva.
2. En Unity Hub pulsa **Add > Add project from disk** y selecciona `ITOffice_Previo2_Pro` (la carpeta que contiene `Assets`, `Packages` y `ProjectSettings`).
3. Ábrelo con Unity 2022.3.62f3 y espera a que termine la importación.
4. Abre `Assets/Scenes/OficinaScene.unity` y pulsa **Play**.
5. Pulsa **INICIAR CAMPAÑA**.

## Campaña de tres niveles

| Nivel | Escenario y reto | Enemigos | Cierre de misión |
|---|---|---:|---|
| 1. Diagnóstico de red | Oficina; reúne cinco evidencias mientras evitas malware-bots | 2 | Sincroniza tres señales para restablecer la conexión |
| 2. Sala de servidores | Centro de datos; recoge sensores, logs, ventilación y respaldo | 3, más rápidos | Sincroniza tres señales con una ventana más corta |
| 3. Respuesta al incidente | Centro de operaciones; investiga phishing y accesos anómalos | 4, más veloces | Aísla el incidente con la calibración más exigente |

## Mecánicas

- **WASD o flechas:** mover al técnico.
- **Shift:** correr; consume resistencia y se recupera al caminar.
- **Q:** activar un escudo de 1,5 segundos; se recarga en 7,5 segundos.
- **F:** emitir un pulso EMP que aturde durante 2,6 segundos a los malware-bots cercanos; se recarga en 8,5 segundos.
- **E:** hablar con Laura, leer estaciones o activar el terminal.
- **Espacio:** detener la señal durante la calibración final. Hay tres sincronizaciones y cada error resta seis segundos; el margen se reduce en cada nivel.
- Al iniciar cada nivel aparece una cuenta de **3 segundos** para observar el escenario; durante ella no se mueve el jugador, los enemigos permanecen quietos y el cronómetro no avanza.
- Las colisiones con malware-bots restan una vida y producen retroceso; el jugador tiene una breve ventana de invulnerabilidad.
- Hay cuatro vidas para toda la campaña. Un contacto con enemigos o dejar vencer el tiempo resta una vida. Completar un nivel recupera una vida.
- El HUD muestra nivel, objetivo actual, evidencias, mini-inventario, vidas, puntaje, tiempo, resistencia y estado de habilidades.
- Cada nivel tiene dos estaciones educativas, una NPC con diálogo, evidencias coleccionables y una terminal que activa la calibración al reunirlas. No hay preguntas tipo quiz.
- Los textos de Laura se pueden editar en `Assets/Resources/MissionDialogueProfile.asset` desde el Inspector.

## Arte y proyecto

- Tres escenarios ilustrados: oficina, sala de servidores y centro de ciberseguridad.
- Ilustraciones propias para el técnico, Laura y los malware-bots.
- Física 2D para movimiento, paredes, escritorios, racks, colisiones y daño.
- `com.unity.modules.physics2d` está incluido en el manifiesto para evitar errores de `Rigidbody2D`/`Collider2D`.
- Se usa `LegacyRuntime.ttf` para evitar el error de `Arial.ttf`.

## Pruebas funcionales sugeridas

| ID | Prueba | Resultado esperado |
|---|---|---|
| P1 | Caminar contra pared, escritorio o rack | La física impide atravesarlo |
| P2 | Pulsar E lejos de un NPC o estación | No se abre ningún panel |
| P3 | Recoger evidencia y volver a pasar por el lugar | Se suma una sola vez |
| P4 | Hablar con Laura y avanzar con E | El diálogo cambia según el nivel |
| P5 | Tocar un malware-bot | Se pierde una vida y ocurre retroceso |
| P6 | Mantener Shift y luego soltarlo | Corre, consume resistencia y esta se recupera |
| P7 | Completar evidencias e interactuar con terminal | Se desbloquea la calibración de señal |
| P8 | Pulsar Espacio fuera de la zona verde | Se descuentan seis segundos y se puede intentar de nuevo |
| P9 | Sincronizar tres señales | Carga el siguiente escenario con más dificultad |
| P10 | Completar los tres niveles | Aparece la pantalla de campaña completada y puntaje final |

Marca las pruebas como aprobadas solo después de ejecutarlas en Unity. El PDF, las capturas, el video y la publicación en GitHub se preparan usando evidencia real de esta versión.


## Edición animada — Centinela

- Agente dibujado con piezas 2D articuladas: marcha, carrera y respiración; aceleración y frenado suaves. Animación procedural en `MotionDesign.cs`, sin clips de Animator.
- Drones carmesí y violetas con rotores animados, sensores luminosos y señal de aturdimiento.
- Cinco diseños de evidencia: chips, routers, registros, llaves y señal de red; flotación, balanceo y partículas al recoger.
- Balizas flotantes en estaciones y terminales.
- Menú con constelaciones animadas. Pantallas de operación completada con bonificación de tiempo antes de continuar. Final con rango y resumen.
- Jefe del nivel 3: Centinela, cinco núcleos. Cada EMP cercano (F) elimina un núcleo. Anuncia las ráfagas iluminando su núcleo; dispara más proyectiles cuando le quedan dos núcleos. Q bloquea impactos. La terminal final solo se habilita tras derrotarlo y reunir las evidencias.
- Nivel 3: 160 segundos. La cuenta de tres segundos se conserva en todos los niveles.

### Verificación adicional en Unity (pendiente de ejecutar)

1. Confirmar marcha y carrera articuladas; colisión contra muebles sin atravesarlos.
2. Comprobar que cada evidencia desaparece con su halo e ilustración y suma solo una vez.
3. Nivel 3: comprobar cinco impactos EMP cercanos, segunda fase, bloqueo con Q y cierre de terminal antes de vencer al jefe.
4. Comprobar pausa de proyectiles/enemigos en diálogos, calibración y transiciones.
5. Completar las tres operaciones y revisar resumen y retorno al menú.

No se ha compilado ni ejecutado esta edición en Unity en el entorno de creación.
