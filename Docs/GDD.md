# Resc - Documento de diseño (GDD)

## 1. Ficha del juego

| Campo | Detalle |
| ------- | --------- |
| Título | Resc |
| Autor/a | Javier Búa Martínez |
| Género | Tower Defense / Estrategia / Habilidad |
| 2D / 3D | 2D |
| Plataformas | Windows |
| Versión de Unity y pipeline | Unity 6 - URP (Universal 2D) |
| Público objetivo y PEGI | Todos los públicos, PEGI 7 |
| Duración de una partida | 10 - 15 min / 3 - 5 min por nivel |
| Repositorio | <https://github.com/Javiresco3/PMDM-Proyecto-Unity> |
| Página de itch.io | |

## 2. Concepto

### Resumen

Resc es un videojuego estilo *Tower Defense* en 2D con vista cenital donde el jugador protege un altar arcano frente a oleadas de criaturas. La generación de maná no depende solo de derrotar enemigos, sino de hacer runas bajo presión de tiempo.

### Pilares de diseño

1. **Doble foco táctico:** Coordinar el posicionamiento estratégico de las defensas en el mapa mientras se resuelven secuencias rúnicas para mantener el flujo constante de maná.
2. **Respuesta inmediata (Game Feel):** Priorizar que cada acción ofrezca una respuesta audiovisual clara y satisfactoria.
3. **Progresión escalonada:** Introducir mecánicas, torres y comportamientos de enemigos de forma gradual nivel a nivel, garantizando una curva de aprendizaje justa.
4. **Accesibilidad en los controles:** Mantener una interacción limpia e intuitiva mediante ratón o teclado para evitar frustración mecánica.

### Referencias

* **Bloons TD:** La perspectiva cenital bidimensional, el desplazamiento de enemigos a lo largo de rutas predefinidas y la colocación estratégica de defensas en nodos con áreas de alcance delimitadas.
* **Runeomicon:** La ambientación arcana y la mecánica de resolver runas bajo presión de tiempo para obtener recursos mágicos.

### Qué lo hace diferente

Elimina los tiempos muertos típicos del género *Tower Defense*. En lugar de esperar a que se acumulen recursos, el jugador participa activamente: cuantas más secuencias rúnicas complete, más maná obtendrá para desplegar nuevas torres, aplicar mejoras o desatar habilidades de control de masas.

---

## 3. Historia y ambientación

### Premisa

Tras siglos de confinamiento, un antiguo hechicero oscuro resurge en las ruinas del Valle de Resc para reclamar su dominio mediante el poder de un monolito arcano. Al advertir su despertar, los reinos humanos organizan expediciones militares inmediatas para marchar sobre el santuario y destruir el obelisco antes de que recupere su fuerza total.

### Protagonista

El jugador encarna al hechicero oscuro resurgido. Desde su altar, canaliza energía rúnica para invocar esbirros, espectros y tótems sombríos que aniquilan a las tropas humanas invasoras a lo largo del sendero.

### Cómo se cuenta la historia

A través de breves textos introductorios al inicio de cada nivel que contextualizan el avance del ejército humano, la degradación visual del entorno hacia parajes cada vez más corruptos y pantallas de victoria o derrota con mensajes narrativos.

## 4. Jugabilidad

### Objetivo

Defender el monolito arcano situado al final del sendero evitando que las tropas invasoras agoten su salud a lo largo de las distintas oleadas de cada nivel.

### Bucle de juego

1. **Analizar la ruta:** Identificar por dónde avanzarán los enemigos en la oleada actual.
2. **Canalizar maná:** Completar patrones de runas en el altar para generar maná rápidamente.
3. **Desplegar y mejorar defensas:** Invocar esbirros y estructuras en las casillas adyacentes al camino respetando la capacidad arcana y mejorar sus atributos.
4. **Intervención directa:** Utilizar habilidades activas de control o daño cuando la línea de defensa se vea desbordada o en situaciones estratégicas, y decidir si adelantar la siguiente oleada a cambio de recursos extra.
5. **Fin de oleada:** Evaluar bajas, recoger maná residual y preparar la siguiente fase.

### Condiciones de victoria y derrota

* **Victoria:** Completar con éxito todas las oleadas del nivel manteniendo al menos 1 punto de vida en el monolito.
* **Derrota:** Si la salud del monolito llega a 0 tras filtrarse demasiados enemigos.

### Progresión

* **Nivel 1:** Sendero de pradera abierta frente a la **milicia rural** (milicianos, exploradores y herreros pesados), runas de 4 teclas, capacidad para 6 esbirros y las 3 invocaciones iniciales (Básico, Cazador y Tótem/Gólem).
* **Nivel 2:** Caminos bifurcados con terreno corrupto frente al **ejército regular** (soldados de acero, cazadores encapuchados y caballeros blindados), runas de 5 teclas, capacidad para 8 esbirros, desbloqueo del Esbirro Glacial (ralentización) y la habilidad activa **Nova de Hielo** (`Tecla 1`).
* **Nivel 3:** Mapa híbrido de triple acceso (cruce en "X" más avenida central recta), asalto masivo de la **Guardia Real** (caballeros de capa roja, caballeros ligeros y caballeros gigantes) encabezado por el **Comandante Real** (jefe final), runas de 6 teclas, capacidad para 10 esbirros, desbloqueo del Esbirro Ígneo (quemadura continua) y la habilidad activa **Tormenta Ígnea** (`Tecla 2`).

---

## 5. Mecánicas

| Mecánica | Descripción | Control | Nivel en el que aparece |
| --- | --- | --- | --- |
| **Invocación de esbirros oscuros** | Invocar criaturas y tótems defensivos sobre casillas válidas del mapa (`1x1`) gastando recursos. | Clic izquierdo | Nivel 1 |
| **Capacidad Arcana (Límite de esbirros)** | Limita el número máximo de invocaciones activas simultáneas (`6` en Nivel 1, `8` en Nivel 2 y `10` en Nivel 3) para priorizar la colocación táctica y las mejoras frente al despliegue masivo. | Automática (se libera al vender) | Nivel 1 |
| **Forja de Runas** | Resolver secuencias rúnicas temporizadas (`Q-W-E-R`) en el panel lateral para generar recursos. Completar una secuencia aplica una recarga de `2s` y un fallo bloquea el panel `2.5s`. La longitud escala por nivel (`4 -> 5 -> 6` teclas). | Teclado (`Q`, `W`, `E`, `R`) | Nivel 1 |
| **Mejora y venta de esbirros** | Seleccionar una torre colocada muestra su círculo de alcance, permite subirla hasta nivel 3 mejorando alcance, cadencia y daño, o venderla recuperando el 70% de los recursos invertidos. | Clic izquierdo sobre torre + HUD | Nivel 1 |
| **Llamada anticipada de oleada** | Permite lanzar la siguiente oleada antes de tiempo desde el `75%` de la oleada activa o durante el descanso de `3s`, otorgando oro extra que decrece progresivamente hasta `0`. | Clic en `Btn_CallWaveEarly` | Nivel 1 |
| **Habilidad activa: Nova de Hielo** | Congela y ralentiza a los enemigos en un radio determinado durante unos segundos e inflige daño ligero. | Tecla `1` o Clic HUD + Clic en mapa | Nivel 2 |
| **Habilidad activa: Tormenta Ígnea** | Daño masivo de fuego en área para despejar acumulaciones críticas de tropas y desgastar al jefe final. | Tecla `2` o Clic HUD + Clic en mapa | Nivel 3 |

## 6. Controles

| Acción | Teclado | Ratón |
| --- | --- | --- |
| **Canalizar Runa (Fuego / Hielo / Naturaleza / Arcano)** | `Q`, `W`, `E`, `R` | - |
| **Seleccionar / Colocar / Inspeccionar esbirro defensor** | - | Clic izquierdo |
| **Cancelar colocación, habilidad o deseleccionar torre** | `Escape` | Clic derecho o Clic fuera |
| **Llamar siguiente oleada anticipadamente** | - | Clic en `Btn_CallWaveEarly` |
| **Activar Nova de Hielo (Nivel 2+)** | `1` | Clic en icono del HUD + Clic en mapa |
| **Activar Tormenta Ígnea (Nivel 3)** | `2` | Clic en icono del HUD + Clic en mapa |
| **Pausa / Menú** | `Escape` / `P` | Clic en botón de pausa |
| **Atajos de depuración de progreso (en `MainMenu`)** | `F9` (desbloquear) / `F10` (reiniciar) | - |

### Aprendizaje de controles

Al iniciar cada nivel se despliega un panel introductorio modal (`Panel_LevelIntro` / `LevelIntroUI`) que pausa el inicio de la primera oleada hasta que el jugador pulsa `¡Defender!`, contextualizando la historia del nivel y resumiendo los controles clave y el rol de los esbirros disponibles o recién desbloqueados. Durante la partida, la Forja de Runas (`Forja Rúnica (Pulsa Q-W-E-R)`), la línea contextual dinámica `Txt_BuildHint` (que muestra coste y especialidad al seleccionar o pasar el cursor sobre cada botón de torre), el aviso superpuesto `Panel_MaxTowers` al alcanzar el límite de invocaciones y el botón interactivo `Btn_CallWaveEarly` refuerzan el aprendizaje pasivo sin interrumpir el ritmo.

## 7. Niveles

### Nivel 1: Sendero del Valle de Resc

* **Objetivo:** Sobrevivir a las 4 oleadas de tropas humanas evitando que la salud del Monolito arcano (`10 PV`) llegue a cero.
* **Elemento nuevo:** Invocación de los 3 esbirros iniciales en cuadrícula (`1x1`) con límite de `6` invocaciones simultáneas, mejora y venta de torres, llamada anticipada de oleadas y Forja de Runas de `4` teclas (`Q-W-E-R`).
* **Escena de Unity:** `Assets/_Project/Scenes/Level_01.unity`
* **Duración y dificultad:** 2,5 - 3 minutos / Dificultad introductoria progresiva (4 oleadas deterministas en un mapa en serpentina de ~`14x23` casillas, con `3` segundos de descanso entre rondas y formaciones combinadas de vanguardia blindada y pelotones rápidos).
* **Contenido opcional:** Superar el nivel manteniendo intactos los 10 puntos de vida del Monolito.

### Nivel 2: Tierras Corruptas

* **Objetivo:** Defender el Monolito (`10 PV`) a lo largo de 5 oleadas simultáneas procedentes de dos frentes independientes (`WaypointPath_North` y `WaypointPath_South`).
* **Elemento nuevo:** Doble ruta de ataque, ampliación de la Forja de Runas a `5` teclas, aumento de la Capacidad Arcana a `8` esbirros, desbloqueo del **Esbirro Glacial (`Tower_Ice`)** y de la habilidad activa **Nova de Hielo (`Tecla 1`)**.
* **Escena de Unity:** `Assets/_Project/Scenes/Level_02.unity`
* **Duración y dificultad:** 3,5 - 4 minutos / Dificultad intermedia (5 oleadas coordinadas por ambos carriles que obligan a dividir defensas y usar ralentización para contener grupos rápidos y blindados).
* **Contenido opcional:** Completar las 5 oleadas sin sufrir daño en el Monolito y maximizando bonificaciones por llamada anticipada.

### Nivel 3: El Asedio al Monolito

* **Objetivo:** Resistir 6 oleadas de asedio total a través de tres accesos y derrotar al **Comandante Real (`Enemy_Human_Boss`)** antes de que alcance el Monolito.
* **Elemento nuevo:** Mapa híbrido de triple frente (cruce central en "X" con `WaypointPath_North` y `WaypointPath_South` atravesado por la avenida recta `WaypointPath_Center`), Forja de Runas de `6` teclas, Capacidad Arcana ampliada a `10` esbirros, desbloqueo del **Esbirro Ígneo (`Tower_Fire`)**, habilidad activa **Tormenta Ígnea (`Tecla 2`)** y combate contra Jefe Final.
* **Escena de Unity:** `Assets/_Project/Scenes/Level_03.unity`
* **Duración y dificultad:** 4,5 - 5 minutos / Dificultad alta (6 oleadas intensas donde la sinergia entre control de masas glacial, daño continuo ígneo y habilidades activas en el cruce central resulta decisiva).
* **Contenido opcional:** Derrotar al Comandante Real conservando el Monolito con la salud completa.

## 8. Personajes y enemigos

### Personaje del jugador

* **El Hechicero de Resc (Representado por el Monolito Arcano):** Núcleo defensivo situado en el extremo derecho del sendero con **10 puntos de vida**. Si los invasores alcanzan su posición, le infligen daño directo; si su salud llega a 0, se produce la derrota.
* **Esbirro Básico (`Tower_Basic`):** Unidad defensiva equilibrada con coste de **50 recursos**, radio de detección de **2.6 unidades**, cadencia de **1.0 disparo/segundo** y proyectiles direccionales de viento de **1 punto de daño** que rotan hacia el objetivo.
* **Esbirro Cazador (`Tower_Fast`):** Unidad ágil de largo alcance (**3.3 unidades**) con coste de **80 recursos**, alta cadencia (**2.0 disparos/segundo**) y proyectiles rápidos de **1 punto de daño**, especializada en interceptar exploradores veloces.
* **Tótem / Gólem Pesado (`Tower_Heavy`):** Estructura de alto impacto con coste de **120 recursos**, corto alcance (**2.2 unidades**), cadencia lenta (**0.6 disparos/segundo**) y proyectiles pesados de **5 puntos de daño**, diseñada para derribar caballeros blindados.
* **Esbirro Glacial (`Tower_Ice`):** Unidad de control desbloqueada en el **Nivel 2** con coste de **75 recursos**, radio de detección de **2.8 unidades** y cadencia de **0.85 disparos/segundo**. Dispara proyectiles congelantes (`Projectile_Ice`) que ralentizan temporalmente a los invasores al impactar (`ApplySlow` + tinte celeste).
* **Esbirro Ígneo (`Tower_Fire`):** Unidad de daño prolongado desbloqueada en el **Nivel 3** con coste de **95 recursos**, radio de detección de **2.6 unidades** y cadencia de **0.75 disparos/segundo**. Reutiliza la base visual del antiguo esbirro de fuego y dispara proyectiles incendiarios (`Projectile_Fire`) que infligen quemadura continua en el tiempo (`ApplyBurn` + tinte anaranjado), acumulable visualmente con la ralentización mediante mezcla de tintes en `EnemyMovement`.

### Enemigos y obstáculos

Las tropas humanas invasoras se estructuran en **4 arquetipos tácticos** cuya apariencia evoluciona visualmente a lo largo de la campaña (de milicia rural en el Nivel 1 a ejército regular en el Nivel 2 y Guardia Real en el Nivel 3) para reforzar la narrativa sin alterar la lectura inmediata de su rol en combate:

* **Infantería Básica (`Enemy_Human_Basic`, `Enemy_Human_Basic_L2`, `Enemy_Human_Basic_L3`):** Tropas estándar que avanzan siguiendo la ruta marcada por waypoints (`WaypointPath`), orientando su sprite horizontalmente (`flipX`). Poseen **6 puntos de vida**, velocidad media (`2.2`), infligen **1 punto de daño** al Monolito si llegan al final y otorgan **5 recursos** al ser abatidas. Evolucionan visualmente de **Miliciano** (Nivel 1) a **Soldado de acero** (Nivel 2) y **Caballero de capa roja** (Nivel 3).
* **Explorador Rápido (`Enemy_Human_Fast`, `Enemy_Human_Fast_L2`, `Enemy_Human_Fast_L3`):** Unidades ligeras de alta velocidad (`3.8`) y baja resistencia (**4 puntos de vida**), diseñadas para avanzar en pelotones compactos y rebasar defensas ocupadas. Infligen **1 punto de daño** al Monolito y otorgan **4 recursos** al ser derrotadas. Mantienen identidad visual en tonos verdes a lo largo de la campaña: **Explorador / Ranger** (Nivel 1), **Cazador encapuchado** (Nivel 2) y **Caballero ligero verde** (Nivel 3).
* **Unidad Pesada / Tanque (`Enemy_Human_Tank_L1`, `Enemy_Human_Tank`, `Enemy_Human_Tank_L3`):** Tropas pesadas de avance lento (`1.2`) y gran resistencia (**25 puntos de vida**). Encabezan las formaciones avanzadas como escudo frente a las torres con fijación de objetivo, infligen **3 puntos de daño** al Monolito si alcanzan la meta y otorgan **15 recursos** al ser eliminadas. Evolucionan visualmente de **Herrero** (Nivel 1) a **Caballero blindado** (Nivel 2) y **Caballero gigante de capa roja** (Nivel 3).
* **Comandante Real (`Enemy_Human_Boss`):** Jefe final del **Nivel 3** con armadura dorada que lidera el asalto por la avenida central recta (`WaypointPath_Center`) en la oleada 6. Presenta mayor escala (`1.45x`), avance implacable (`0.85`), **90 puntos de vida**, recompensa de **50 recursos** e inflige **10 puntos de daño** al Monolito (derrota inmediata si alcanza el objetivo).

## 9. Interfaz y flujo de pantallas

### Diagrama de flujo

`Menú Principal (MainMenu)` $\rightarrow$ `Selector de Niveles (Panel_LevelSelect con desbloqueo progresivo)` $\rightarrow$ `Introducción de Nivel (Panel_LevelIntro)` $\rightarrow$ `Oleada en curso (Combate, Forja de Runas, Invocación y Habilidades Activas)` $\leftrightarrow$ `Menú de Pausa (Escape / P)` $\rightarrow$ `Descanso entre oleadas` $\rightarrow$ `Fin de partida (Panel Victoria con desbloqueo de siguiente nivel o Panel Derrota)` $\rightarrow$ `Siguiente Nivel, Reinicio o MainMenu`

### HUD

La interfaz de partida (`MainCanvas`, escalada a `1920x1080` mediante *Scale With Screen Size*) utiliza paneles oscuros tipo cartel para garantizar la legibilidad sobre el terreno:

* **Panel Superior Izquierdo (`Panel_LeftHUD`):** Muestra los puntos de vida restantes del Monolito (`Txt_BaseHealth`) y el saldo de recursos disponibles (`Txt_Gold`), acompañado del botón de acceso rápido a pausa (`Btn_HudPause`).
* **Panel Superior Derecho (`Panel_RightHUD`):** Muestra la cuenta atrás previa a cada asalto y el progreso de rondas (`Txt_Wave`).
* **Botón de Llamada Anticipada (`Btn_CallWaveEarly` / `EarlyWaveButtonUI`):** Situado en la parte superior central; aparece a partir del `75%` de duración estimada de la oleada activa y durante el descanso de `3` segundos, indicando la bonificación de oro decreciente hasta `0` y permitiendo solapar la siguiente oleada.
* **Panel Superior-Medio Derecho (`Panel_RuneForge` / `RuneForgeUI`):** Situado debajo de `Panel_RightHUD` para mantener despejado el Monolito. Muestra dinámicamente la secuencia activa según el nivel (`4`, `5` o `6` teclas `Q-W-E-R`) con códigos de color elemental, barra de tiempo restante, bloqueo rojo de `2.5s` por fallo y estado verde de recarga (`completionCooldown` de `2s`) tras cada acierto.
* **Panel Inferior Central (`Panel_BottomHUD` / `TowerSelectorUI`):** Barra compacta que aloja los 5 esbirros de la campaña desde el Nivel 1 (3 iniciales + Glacial en Nivel 2 + Ígneo en Nivel 3), mostrando nombre, coste, resaltado verde de la selección activa y candado visual (`Panel_Lock`) sobre las unidades todavía bloqueadas (`IsUnlocked` en `BuildManager`).
* **Ayuda Dinámica de Esbirros (`Txt_BuildHint` / `BuildHudInfoUI`):** Línea informativa situada sobre `Panel_BottomHUD` que actualiza en vivo el nombre, coste y especialidad de cada esbirro al seleccionarlo o pasar el cursor por encima (`TowerButtonHover`).
* **Capacidad Arcana y Aviso de Límite (`Panel_TowerLimit` y `Panel_MaxTowers`):** Contador colocado a la derecha de `Panel_BottomHUD` que refleja las invocaciones activas frente al tope del nivel (`6 / 8 / 10`). Al alcanzarse el límite, `Panel_MaxTowers` cubre la barra de invocación recordando que se debe mejorar o vender una unidad, ocultándose de inmediato al liberar un hueco.
* **Panel Inferior Izquierdo (`Panel_TowerInspector` / `TowerActionUI`):** Panel contextual que se despliega al hacer clic sobre una torre ya construida, mostrando su nivel, estadísticas actuales, botón de mejora (reactivo al saldo disponible) y botón de venta con reembolso del 70%.
* **Panel Inferior Derecho (`Panel_Abilities` / `ActiveAbilityUI`):** Muestra las dos habilidades activas (`Nova de Hielo` en tecla `1` y `Tormenta Ígnea` en tecla `2`) con estado bloqueado en niveles previos, enfriamiento radial (`Radial 360`), contador en segundos y resaltado durante el apuntado.
* **Interfaz en Espacio de Mundo (*World Space*):** Cada enemigo incorpora sobre su cabeza un `Canvas` local con un `Slider` de salud bicolor (verde/rojo) que se actualiza reactivamente al recibir daño.

### Menús

* **Menú Principal (`MainMenu.unity` / `MainMenuUI`):** Escena inicial del juego con el título de la obra, acceso al selector de campaña (`Jugar`), panel informativo de controles (`Controles`, actualizado con `1` y `2`) y cierre de aplicación (`Salir`).
* **Selector de Niveles (`Panel_LevelSelect` / `LevelSelectUI`):** Panel modal desplegado al pulsar `Jugar` en `MainMenu` que muestra los tres niveles de la campaña. Los niveles 2 y 3 permanecen bloqueados visualmente hasta superar el nivel inmediatamente anterior (progreso persistente mediante `PlayerPrefs` en `LevelProgress.cs`), e incluye atajos de prueba (`F9` para desbloquear todos y `F10` para reiniciar el progreso) y cierre con `Escape`.
* **Panel de Introducción de Nivel (`Panel_LevelIntro` / `LevelIntroUI`):** Ventana modal que aparece al cargar cada escena deteniendo la simulación (`Time.timeScale = 0`) hasta que el jugador pulsa `¡Defender!`; presenta el contexto narrativo del nivel y un resumen de las mecánicas y unidades disponibles.
* **Menú de Pausa (`Panel_Pause` / `PauseUI`):** Panel modal activable en cualquier momento de la partida mediante las teclas `Escape`, `P` o el botón del HUD; detiene la simulación (`Time.timeScale = 0`) y permite `Continuar`, `Reiniciar` el nivel o volver al `Menú Principal`.
* **Panel de Victoria (`Panel_Victory`):** Pantalla modal oscura superpuesta al completar todas las oleadas con texto narrativo de victoria; detiene la simulación (`Time.timeScale = 0`), desbloquea automáticamente el siguiente nivel y ofrece los botones `Siguiente Nivel` (`Btn_VictoryNext`, oculto en el Nivel 3), `Volver a jugar` y `Menú Principal`.
* **Panel de Derrota (`Panel_Defeat`):** Pantalla modal que se activa cuando la salud del Monolito llega a cero con mensaje narrativo de derrota, bloqueando la interacción con el tablero y permitiendo reiniciar la partida o regresar al `Menú Principal`.

## 10. Dirección de arte

### Estilo visual

Pixel Art 2D con perspectiva cenital (*Top-Down*) estandarizado a **16 PPU (Pixels Per Unit)**, filtrado **Point (no filter)** y sin compresión para conservar bordes nítidos sin difuminado.

### Paleta de colores

* **Entorno y camino:** Tonos naturales de pradera y tierra delimitados mediante Tilemaps para contrastar claramente la ruta transitable frente a las zonas de construcción.
* **Facciones:** Tonos cálidos y metálicos para las tropas humanas invasoras frente a tonos oscuros, púrpuras y destellos mágicos para el Monolito y los esbirros invocados.
* **Interfaz y feedback:** Rojo intenso (`#FF3B3B`) para alertas de derrota y daño, verde brillante (`#00FF20`) para salud activa y casillas construibles válidas, y amarillo dorado (`#FFD700`) para recursos y victoria.

### Tipografías

TextMeshPro (`TMP_Text`) configurado con fuente legible de alto contraste sobre fondos oscuros semitransparentes.

### Moodboard

Inspirado en juegos Pixel Art de fantasía oscura y estrategia cenital como *Kingdom Rush* (en su claridad de lectura de nodos y rutas) y *Vampire Survivors* / *Microfantasy* en la estética de sprites de 16x16.

### Justificación de la coherencia

Todos los paquetes gráficos seleccionados comparten la misma cuadrícula base de 16x16 píxeles y perspectiva cenital uniforme, evitando mezclas de resolución o ángulos de cámara incompatibles entre escenarios, personajes, proyectiles y UI.

## 11. Sonido y música

### Estilo musical

### Pistas de música

### Efectos de sonido

### Organización del audio

## 12. Efectos visuales y game feel

### Efectos visuales y partículas

* Efectos visuales procedentes de *Pixel Magic Sprite Effects* (`TimedEffect`): sello de invocación oscuro animado fotograma a fotograma (`VFX_SummonDark` mediante `Animator`) al desplegar esbirros, e impactos elementales diferenciados por tipo de ataque (`VFX_HitFire`, `VFX_HitArcane` y `VFX_HitRock`) que acompañan al enemigo golpeado a la altura del torso.
* Proyectiles diferenciados por rol (`Projectile_Magic` direccional de viento con rotación hacia el objetivo, `Projectile_Fast`, `Projectile_Heavy`, `Projectile_Ice` y `Projectile_Fire`) que persiguen dinámicamente al objetivo fijado mediante `Rigidbody2D` en `FixedUpdate`.
* Barras de vida flotantes por enemigo con actualización instantánea al recibir cada golpe.
* Ciclos de caminata animados (`Animator` + `AnimatorController` en bucle) en los prefabs de tropas humanas (`Enemy_Human_Basic`, `Enemy_Human_Fast`, `Enemy_Human_Tank` y `Enemy_Human_Boss`), con velocidad de reproducción escalada según la rapidez de cada unidad y pivote unificado en `Bottom`.
* Indicador circular de área en tiempo real (`AbilityTargetIndicator`) y explosiones mágicas de área (`VFX_IceNova` y `VFX_Firestorm`) al apuntar y lanzar habilidades activas sobre el mapa.

### Iluminación

Iluminación plana 2D (URP 2D) para garantizar máxima claridad visual en todo el mapa sin zonas oscuras que oculten enemigos o casillas.

### Cámara

Cámara ortográfica fija encuadrando la totalidad del sendero, las casillas construibles y el Monolito para ofrecer visión táctica completa sin necesidad de desplazamiento.

### Técnicas de game feel

* **Parpadeo reactivo de daño (`EnemyHitFlash`):** Cada impacto reduce la salud del enemigo y tiñe brevemente su sprite (`0.08s`) para confirmar visualmente el golpe sin depender exclusivamente del audio.
* **Textos flotantes en espacio de mundo (`FloatingText` / `GameFeelManager`):** Retroalimentación textual ascendente con desvanecimiento suave al abatir enemigos (`+5`, `+4`, `+15`, `+50`), al canalizar secuencias rúnicas sobre el Monolito y al subir de nivel una torre (`¡Nivel 2!`, `¡Nivel 3!`).
* **Feedback de estados alterados y habilidades activas:** La ralentización (*Nova de Hielo* y *Esbirro Glacial*) tiñe de azul celeste a los enemigos, la quemadura (*Esbirro Ígneo*) los tiñe de naranja y ambos efectos se mezclan cromáticamente cuando coinciden sobre un mismo objetivo (`EnemyMovement`). Además, `Panel_Abilities` muestra enfriamiento radial (`Radial 360`), contador en segundos y resaltado al apuntar (`ActiveAbilityUI`).
* **Previsualización cromática en cuadrícula:** Al desplazar el cursor sobre el terreno (`FreeBuildController`), un indicador visual se encaja automáticamente en la baldosa (`1x1`) bajo el ratón y se tiñe de verde si la casilla está libre, hay capacidad arcana y saldo suficiente, o de rojo en caso contrario; se oculta automáticamente al apuntar habilidades o inspeccionar torres.
* **Feedback de Forja de Runas:** Cada pulsación correcta oscurece el nodo rúnico completado, el éxito otorga recursos inmediatos con recarga verde de `2s` y el fallo tiñe de rojo las casillas durante los `2.5s` de bloqueo.
* **Fijación de objetivo (*Target Lock*) y orientación:** Las torres mantienen el foco sobre un mismo enemigo hasta abatirlo o hasta que abandona su radio de alcance, volteando su sprite horizontalmente (`flipX`) hacia el objetivo al igual que los enemigos según su sentido de marcha.
* Ciclos de caminata animados (`Animator` + `AnimatorController` en bucle) en los 10 prefabs de tropas humanas de la campaña (3 niveles visuales por arquetipo más el Comandante Real), con velocidad de reproducción escalada según la rapidez de cada unidad y pivote unificado en `Bottom`.

## 13. Recursos de terceros

| Recurso | Tipo | Autor | Licencia | Enlace | Dónde se usa |
| --------- | ------ | ------- | ---------- | -------- | -------------- |
| **Free RPG Tileset 16x16** | Gráfico (Tileset 2D) | Pipoya | Gratuito (Uso libre / TOS Pipoya) | <https://pipoya.itch.io/free-rpg-tileset-16x16> | Terrenos abiertos, caminos y vegetación en los niveles |
| **16x16 Free NPC Pack** | Gráfico (Sprites 2D) | Superdark | Gratuito / CC0 | <https://superdark.itch.io/16x16-free-npc-pack> | Tropas humanas invasoras (aldeanos, soldados, caballeros) |
| **Enchanted Forest Characters** | Gráfico (Sprites 2D) | Superdark | Gratuito / CC0 | <https://superdark.itch.io/enchanted-forest-characters> | Comandante / Caballero dorado (Jefe final humano) |
| **Microfantasy** | Gráfico (Sprites 2D) | 0x72 | CC0 (Dominio Público) | <https://0x72.itch.io/microfantasy> | Esbirros oscuros invocados como defensas del jugador |
| **16x16 Dungeon Tileset II** | Gráfico (Sprites 2D) | 0x72 | CC0 (Dominio Público) | <https://0x72.itch.io/dungeontileset-ii> | Monolito arcano central y criaturas adicionales |
| **Pixel Magic Sprite Effects** | Gráfico (VFX 2D) | FoozleCC | Gratuito (Uso en juegos) | <https://foozlecc.itch.io/pixel-magic-sprite-effects> | Proyectiles elementales, magias de runas e impactos |
| **6 Tracks Music Pack** | Audio (Música) | Alkakrab | Gratuito con atribución | <https://alkakrab.itch.io/6tracksmusipack> | Música de fondo en niveles y menús |

## 14. Declaración de uso de IA

### Herramientas utilizadas

* **Gemini (Google):** Asistente utilizado como apoyo de redacción, estructuración documental, soporte técnico puntual y generación guiada de código.
* **Extensión Continue** (en VS Code) conectada a la API de Google Gemini.

### Áreas de uso

* **Redacción y formalización del GDD:** Apoyo en la estructuración de la documentación y en la redacción formal de los conceptos, mecánicas y apartados de diseño definidos por el autor.
* **Código:** Generación de estructuras base de scripts, consultas de sintaxis, refactorización y depuración bajo las restricciones de rendimiento y arquitectura fijadas en `AGENTES.md`. A continuación se detalla cada script implementado con asistencia de IA y su rol:

| Script | Rol / Funcionalidad asistida |
| --- | --- |
| `WaypointPath.cs` | Gestión del array serializado de waypoints y renderizado de líneas de ruta con Gizmos en el editor. |
| `EnemyMovement.cs` | Desplazamiento frame a frame (`Vector3.MoveTowards`), orientación de sprite horizontal (`flipX`) y daño a la base al llegar a la meta. Ampliado con ralentización temporal (`ApplySlow`) y gestión visual combinada de estados alterados (ralentización celeste y quemadura anaranjada). |
| `EnemySpawner.cs` | Temporizador de spawn a intervalos fijos, instanciación tipada de prefabs e inyección de la ruta en tiempo de ejecución. |
| `BaseHealth.cs` | Singleton del Monolito, gestión del daño recibido y disparo de eventos de fin de partida (`Action`). |
| `BaseHealthUI.cs` | Suscripción a eventos de salud para actualización reactiva del texto TextMeshPro sin sobrecargar el bucle `Update`. |
| `Tower.cs` | Detección perimetral de enemigos en rango mediante `Physics2D.OverlapCircle` con `ContactFilter2D` (sin asignación de memoria), orientación horizontal hacia el objetivo, progresión de mejoras y control de cadencia de disparo. |
| `Projectile.cs` | Movimiento físico cinemático en `FixedUpdate` (`Rigidbody2D`), persecución hacia el torso del objetivo cacheando su `Collider2D` (`bounds.center`), rotación opcional (`rotateTowardsTarget` + `rotationAngleOffset`) y aplicación modular de daño, ralentización y quemadura al impactar. |
| `EnemyHealth.cs` | Control de puntos de vida del enemigo, recepción de impactos de proyectiles, daño periódico por quemadura (`ApplyBurn`) con refresco de duración y destrucción controlada con eventos. |
| `EnemyHealthBar.cs` | Vinculación reactiva del Slider de salud en espacio de mundo (*World Space*) mediante eventos desacoplados, sin llamadas en bucle `Update`. |
| `EconomyManager.cs` | Gestión centralizada de recursos (oro), validación de transacciones y disparo de eventos de saldo. |
| `EconomyUI.cs` | Refresco reactivo del contador de oro en la interfaz mediante eventos C#, sin sobrecarga de polling. |
| `WaveManager.cs` | Control de flujo de rondas, lanzamiento concurrente de grupos mixtos por múltiples rutas (`overridePath`), llamada anticipada desde el 75% con oro decreciente, soporte de oleadas solapadas y balance de enemigos activos. |
| `WaveUI.cs` | Actualización basada en eventos del estado de oleadas, cuenta atrás y victoria en TextMeshPro. |
| `BuildManager.cs` | Singleton gestor del catálogo de torres (`isUnlocked`, `shortDescription`), selección por índice, límite de capacidad arcana (`maxTowers`), validación de saldo económico e instanciación sobre el mapa. |
| `TowerSlot.cs` | Prototipo inicial de casillas fijas construibles mediante eventos de ratón y retroalimentación visual de coste. |
| `FreeBuildController.cs` | Controlador global de construcción con ajuste automático a cuadrícula (`SnapToGrid`), validación física sin asignación de memoria (`OverlapCircle`), bloqueo preventivo durante el apuntado de habilidades e indicador visual de baldosa bajo el cursor. |
| `TowerSelectorUI.cs` | Gestión reactiva de los 5 botones compactos de `Panel_BottomHUD` con etiquetas de coste, estado bloqueado (`Panel_Lock`), colores de selección y limpieza de *listeners*. |
| `GameManager.cs` | Singleton de flujo de partida (`Intro`, `Playing`, `Paused`, `Victory`, `Defeat`), suscripción a condiciones de victoria/derrota, desbloqueo de progreso, pausa y transición entre escenas. |
| `GameEndUI.cs` | Activación reactiva de los paneles de Victoria y Derrota y vinculación limpia de botones de siguiente nivel, reinicio y menú principal. |
| `RuneForgeManager.cs` | Gestor de la mecánica diferencial de Forja de Runas (`Q-W-E-R`) con Input System, longitud escalable, temporizador de secuencia, bloqueo por fallo, recarga de `2s` tras acierto y recompensa de recursos. |
| `RuneForgeUI.cs` | Interfaz reactiva del panel lateral de runas con colores elementales, ocultado automático de ranuras inactivas, barra de temporizador y estados de bloqueo y recarga sin consultas en `Update`. |
| `PauseUI.cs` | Gestión reactiva del menú de pausa en partida (`Escape` / `P` / HUD) y botones de reanudación, reinicio y retorno al menú principal. |
| `MainMenuUI.cs` | Controlador de la escena de Menú Principal (`MainMenu`) para panel de controles y salida limpia de la aplicación. |
| `TowerRangeIndicator.cs` | Renderizado del perímetro de alcance de la torre seleccionada mediante `LineRenderer` con buffer preasignado sin recolección de basura. |
| `TowerSelectionManager.cs` | Gestor Singleton de selección de torres colocadas, coordinación del indicador de rango y ejecución de mejoras y ventas con notificación de hueco libre a `BuildManager`. |
| `TowerActionUI.cs` | Panel contextual reactivo para mostrar estadísticas, mejorar atributos y vender esbirros colocados sin uso de `Update`. |
| `TimedEffect.cs` | Autodestrucción temporizada de efectos visuales mágicos instanciados con seguimiento opcional del objetivo sin consumo en `Update`. |
| `EnemyHitFlash.cs` | Parpadeo reactivo del sprite enemigo al recibir daño mediante corrutina con `WaitForSeconds` cacheado. |
| `FloatingText.cs` | Animación ascendente y desvanecimiento progresivo de textos informativos en espacio de mundo (*World Space*). |
| `GameFeelManager.cs` | Orquestador desacoplado de partículas de invocación y textos flotantes suscrito a eventos de construcción, mejora, bajas y runas. |
| `LevelIntroUI.cs` | Controlador del panel modal de introducción por nivel con pausa inicial, textos narrativos configurables por escena y resumen de controles. |
| `ActiveAbilityManager.cs` | Gestor de habilidades activas (`Nova de Hielo` y `Tormenta Ígnea`) con desbloqueo progresivo por nivel, apuntado en área, *cooldowns*, bloqueo de clic en fotograma (`IsBlockingPointerInput`) y detección sin asignaciones de memoria. |
| `ActiveAbilityUI.cs` | Controlador visual de las ranuras de habilidades activas en el HUD con estado bloqueado, enfriamiento radial y resaltado de apuntado. |
| `LevelProgress.cs` | Sistema estático de guardado de progreso mediante `PlayerPrefs` que registra el nivel máximo desbloqueado al superar cada escenario. |
| `LevelSelectUI.cs` | Controlador del panel modal de selección de niveles en `MainMenu` con gestión de botones bloqueados/desbloqueados, cierre con `Escape` y atajos de depuración (`F9`/`F10`). |
| `EarlyWaveButtonUI.cs` | Controlador del botón de llamada anticipada de oleada (`Btn_CallWaveEarly`) que actualiza la recompensa de oro decreciente y lanza la siguiente oleada bajo demanda. |
| `BuildHudInfoUI.cs` | Gestor del HUD de construcción: sincroniza el contador de capacidad arcana (`Panel_TowerLimit`), el panel superpuesto de límite alcanzado (`Panel_MaxTowers`) y el texto contextual `Txt_BuildHint`. |
| `TowerButtonHover.cs` | Detector ligero (`IPointerEnterHandler` / `IPointerExitHandler`) que muestra el rol y coste de cada esbirro en `Txt_BuildHint` al pasar el ratón sobre los botones de `Panel_BottomHUD`. |

### Modificaciones y adaptaciones

* Todas las propuestas de redacción y estructuración han sido revisadas, filtradas y validadas por el autor para asegurar que reflejan fielmente el diseño previsto.
* Todo el código generado con asistencia de IA ha sido revisado, depurado y validado bajo la lista de comprobaciones de rendimiento de Unity (sin `GetComponent` en bucles, sin operadores de nulidad conflictivos y con gestión de memoria limpia), garantizando la capacidad de defenderlo y modificarlo en clase.

### Confirmación de recursos no generados por IA

* Se confirma que **ningún recurso gráfico, sprite, modelo 3D, textura, música, efecto de sonido ni efecto visual** ha sido generado mediante herramientas de inteligencia artificial generativa.
* Todos los assets de terceros empleados provienen de repositorios y autores que garantizan no usar IA en su creación, y cuentan con sus licencias correspondientes declaradas en la sección 13.

## 15. Aspectos técnicos

### Estructura del proyecto

Todo el contenido propio del desarrollo se centraliza bajo `Assets/_Project/` organizado por responsabilidades (`Scenes`, `Scripts/Core`, `Scripts/Combat`, `Scripts/Enemies`, `Scripts/UI`, `Prefabs/Combat`, `Prefabs/Enemies`, `Prefabs/UI`). Se establece un estándar de formato unificado mediante `.editorconfig`, y las directrices de arquitectura y restricciones para el desarrollo asistido quedan fijadas en `AGENTES.md`.

### Arquitectura del código

* **Patrón Singleton desacoplado:** Los gestores centrales (`GameManager`, `WaveManager`, `EconomyManager`, `BuildManager`, `TowerSelectionManager`, `ActiveAbilityManager`, `BaseHealth` y `RuneForgeManager`) exponen una instancia estática controlada con limpieza en `OnDestroy()`.
* **Programación reactiva basada en eventos (`Action`):** Toda la interfaz (`BaseHealthUI`, `EconomyUI`, `WaveUI`, `EarlyWaveButtonUI`, `GameEndUI`, `PauseUI`, `LevelIntroUI`, `TowerSelectorUI`, `BuildHudInfoUI`, `TowerActionUI`, `ActiveAbilityUI`, `RuneForgeUI` y `EnemyHealthBar`) se suscribe a eventos C# en `Start` y se desuscribe estrictamente en `OnDestroy`, eliminando consultas repetitivas en `Update`.
* **Optimización de memoria y CPU:** Uso de `Physics2D.OverlapCircle` con `ContactFilter2D` y buffers preasignados (`Collider2D[]`) en detección de enemigos (`Tower`), áreas de habilidades (`ActiveAbilityManager`) y validación de cuadrícula (`FreeBuildController`) para garantizar cero recolección de basura (*zero GC Alloc*), prohibición de `GetComponent` o `Find` en bucles continuos, y comprobaciones explícitas de nulidad sobre objetos de Unity.

### Paquetes de Unity

* **Universal Render Pipeline (URP 2D):** Renderizado 2D optimizado con ordenación por *Sorting Layers* (`Default`, `Gameplay`, `UI_World`) y *Y-Sorting* por eje personalizado (`0, 1, 0`).
* **Input System Package (New):** Configuración exclusiva (`Active Input Handling: Input System Package (New)`) con `InputSystemUIInputModule` en los `EventSystem` de todas las escenas para lectura de teclado y ratón sin avisos de deprecación en Unity 6.
* **TextMeshPro (TMP):** Renderizado nítido de textos en pantalla.
* **Unity UI (uGUI):** Gestión de Canvas, Horizontal Layout Groups, Sliders y paneles modales.

### Guardado de datos

El progreso de campaña (nivel máximo desbloqueado) persiste entre sesiones mediante `PlayerPrefs` a través de la clase estática `LevelProgress.cs` (`HighestUnlockedLevel`), actualizándose automáticamente en `GameManager.TriggerVictory()`. El estado de cada partida en curso se reinicia limpiamente al recargar o cambiar de escena mediante `SceneManager.LoadScene`.

### Problemas técnicos y soluciones

* **Oclusión bidireccional entre torres y enemigos (Y-Sorting):** Al usar una capa fija superior para las torres, los enemigos que pasaban por debajo quedaban ocultos tras la base de la torre. Se solucionó configurando `Transparency Sort Mode: Custom Axis (0, 1, 0)` en el asset `Renderer2D` de URP e igualando el `Order in Layer` (`2`) en la capa `Gameplay` para torres, enemigos y el Monolito.
* **Superposición de renderizado entre escenario y personajes:** Los enemigos quedaban ocultos bajo las baldosas del camino; se resolvió definiendo las capas de ordenación `Default` (terreno) y `Gameplay` (entidades dinámicas) y forzando `Z = 0` en el punto de aparición.
* **Deformación del componente Slider en barras de vida y temporizadores:** Unity aplica por defecto una textura redondeada (`UISprite`) y márgenes internos pensados para un tirador (*Handle*); se resolvió eliminando el tirador, reseteando los márgenes de `Fill Area` a `0` y trabajando con rangos directos.
* **Obsolescencia de `OverlapCircleNonAlloc`:** En Unity 6 el método emite advertencia de obsolescencia; se migró a `Physics2D.OverlapCircle` con `ContactFilter2D` manteniendo cero asignaciones de memoria.
* **Bloqueo de lectura de ratón y alineación de cuadrícula:** En Unity 6 el nuevo paquete de entrada bloqueaba `Input.mousePosition`; inicialmente se habilitó `Both` y se implementó redondeo por coordenadas (`SnapToGrid`) alineado con las baldosas del mapa (`Edit -> Snap All Axes`), migrando finalmente todos los controles a `UnityEngine.InputSystem`.
* **Desalineación de animaciones al usar pivotes distintos:** Al crear los clips de caminata de `Enemy_Human_Fast` y `Enemy_Human_Tank` con el pivote en `Center`, las tropas quedaban hundidas respecto al sendero. Se corrigió cambiando el pivote de los fotogramas a `Bottom` en el *Sprite Editor* sin rehacer los clips y reajustando el `Offset Y` del `CircleCollider2D` y la altura de su barra de vida.
* **Desincronización del 5º hueco de runas entre niveles:** Al ampliar `Panel_RuneForge` a 5 casillas en el Prefab `MainCanvas`, el Nivel 1 mostraba el quinto cuadrado vacío hasta guardar y aplicar correctamente los *overrides* en el Prefab para que `RuneForgeUI` ocultara automáticamente las casillas sobrantes (`i < sequence.Length`).
* **Lectura de entrada heredada en la Forja de Runas:** Se detectó que `RuneForgeManager.cs` seguía empleando `Input.GetKeyDown`; se migró a `UnityEngine.InputSystem.Keyboard.current` para cumplir con Unity 6 y `AGENTES.md`.
* **Continuidad de la recompensa al adelantar oleadas:** Para evitar que el oro ofrecido por `Btn_CallWaveEarly` volviera a subir al terminar una oleada activa y entrar en el descanso de `3` segundos, `WaveManager` conserva en `cooldownStartReward` la recompensa restante del tramo anterior y sigue reduciéndola hasta `0`.
* **Referencias desactualizadas en instancias de `MainCanvas`:** Tras añadir `Panel_MaxTowers` al Prefab y `shortDescription` en `BuildManager`, el Nivel 1 mostraba inicialmente el aviso de límite activo y textos por defecto; se corrigió revirtiendo el *override* local de `Limit Reached Overlay` en `Level_01` y rellenando las descripciones por escena en `BuildManager`.
* **Aviso de deprecación de `Input Manager` en Unity 6:** Aunque todos los scripts empleaban el paquete *Input System*, la configuración heredada del proyecto mantenía activo el gestor antiguo. Se resolvió cambiando `Active Input Handling` a `Input System Package (New)` en *Project Settings → Player* y verificando `InputSystemUIInputModule` en el `EventSystem` de todas las escenas.
* **Orientación de proyectiles con punta direccional:** El proyectil de viento del nuevo esbirro básico se desplazaba hacia el enemigo sin girar su sprite. Se añadió rotación física opcional (`rb.MoveRotation` en `FixedUpdate` más alineación inicial en `SetTarget`) con `rotationAngleOffset` configurable en el Inspector para adaptar cualquier ángulo base de sprite.
* **Desincronización de `Panel_BottomHUD` en `Level_03`:** Al ampliar el Prefab `MainCanvas` a 5 ranuras de torre, los *overrides* locales de `TowerSelectorUI` en la escena `Level_03` impedían actualizar textos y colores hasta revertir el componente al estado del Prefab y verificar el catálogo de `BuildManager`.
* **Desplazamiento de la barra de vida sobre los nuevos prefabs de enemigos:** Al crear las 6 variantes visuales nuevas, varios fotogramas de caminata conservaban el pivote por defecto en `Center` frente al sprite base, provocando que al reproducirse la animación en Play Mode el sprite subiera y la barra de vida quedara a media altura del torso. Se corrigió unificando el pivote de todos los fotogramas en `Bottom` desde el *Sprite Editor* y ajustando la altura del `Canvas` de vida.
* **Proyectiles impactando en los pies de los enemigos:** Al unificar el pivote de todos los enemigos en `Bottom`, `target.position` correspondía a la base de los pies y los proyectiles volaban hacia el suelo. Se resolvió en `Projectile.cs` cacheando el `Collider2D` del objetivo una única vez en `SetTarget()` (sin llamadas a `GetComponent` en `FixedUpdate`) para dirigir la trayectoria y la rotación hacia `targetCollider.bounds.center`, respetando automáticamente el `Offset Y` y la escala de cada enemigo.
* **Incoherencia visual entre el terreno de Pipoya y los sprites con contorno negro:** Al revisar `Level_01` decorado con *Free RPG Tileset* (Pipoya), su sombreado suave sin contornos contrastaba en exceso frente a los enemigos (*Superdark*) y defensas (*0x72*), incluso aplicando tintes de color. Se resolvió migrando el diseño de los escenarios a *16x16 Dungeon Tileset II* (0x72) con estética de ruinas y mazmorras, unificando trazo y paleta en toda la escena.
* **Solapamiento entre enemigos, columnas de entrada/salida y muros inferiores:** Al colocar columnas flanqueando la entrada y salida de `Level_01`, los enemigos se dibujaban por encima de ellas y, al subir las columnas a `Gameplay` o cambiar su pivote a `Bottom`, atravesaban los muros situados justo debajo. Se solucionó estableciendo una jerarquía fija de `Order in Layer` en `Gameplay` (`2` para enemigos, `3` para las columnas frontales del pórtico y `4` para los tramos de muro inferiores).
* **Ausencia y saturación excesiva del indicador de colocación en `Level_01`:** Tras rehacer el escenario se perdió la referencia `Placement Indicator` en `FreeBuildController`, impidiendo visualizar la cuadrícula válida/inválida. Se creó un nuevo objeto `PlacementIndicator` (`1x1`, `Sorting Layer: Gameplay`, `Order in Layer: 1`), se reasignó en el Inspector y se redujo la opacidad (*Alpha*) de `Valid Color` e `Invalid Color` para integrarlo sobre la piedra oscura.

### Errores conocidos

### Errores conocidos

* `Level_02` en curso de migración visual a `0x72` (pendiente de diferenciar visualmente el suelo de los caminos, recortar la esquina inferior derecha y añadir grietas, trampas y `BoxCollider2D` en `BlockedZone`), y `Level_03` pendiente de migrar.
* Pendiente de aumentar la opacidad de `Panel_Lock` en `Panel_BottomHUD` para evitar que el texto `Bloq.` se solape con el nombre de las torres bloqueadas, y de actualizar textos del HUD/narrativa (`Txt_BuildHint` y `LevelIntroUI`) a la nueva ambientación de ruinas y criptas al concluir los tres mapas.

## 16. Diario de desarrollo

### 2026-10-09

* **Qué se ha hecho:** Creación del repositorio unido a Unity y de la ficha de juego.
* **Problemas surgidos:** Me costó unir Unity con GitHub en un repositorio.
* **Decisiones de diseño:** Ninguna.

### 2026-10-12

* **Qué se ha hecho:** Se hacen los puntos: concepto, historia y ambientación, jugabilidad y mecánicas.
* **Problemas surgidos:** Ninguno.
* **Decisiones de diseño:** Se adopta un modelo de Tower Defense 2D cenital (estilo Bloons) con un sistema de resolución de secuencias rúnicas para acelerar la generación de maná.

### 2026-10-22

* **Qué se ha hecho:** Selección y auditoría definitiva de los assets visuales y de audio. Actualización del GDD para alinear historia, enemigos humanos y defensas oscuras con los paquetes elegidos.
* **Problemas surgidos:** Se detectaron incongruencias de perspectiva (mezcla de vista lateral con cenital) en los borradores iniciales de assets; se resolvió unificando todo bajo estándar Top-Down de 16x16 libre de IA.
* **Decisiones de diseño:** Los mapas serán abiertos mediante el tileset de Pipoya y las defensas serán esbirros oscuros invocados estáticos para reforzar la temática del hechicero frente a los invasores humanos.

### 2026-10-23

* **Qué se ha hecho:** Configuración del entorno de desarrollo en Visual Studio Code. Creación de `AGENTES.md` para establecer las directrices de arquitectura y reglas para asistentes de IA, e integración de `.editorconfig` para estandarizar el formato de C#. Configuración de la extensión Continue conectada con la API de Gemini.
* **Problemas surgidos:** Comprender la gestión de claves de API en entornos de usuario del aula y la delimitación de permisos de la IA en scripts de Unity.
* **Decisiones de diseño:** Se adopta un flujo de trabajo con asistencia en editor sujeto a revisión estricta de código, prohibición de modificar archivos `.meta` externamente y commits previos de respaldo en Git.

### 2026-11-09

* **Qué se ha hecho:**
  * Limpieza estructural del repositorio, consolidación de subcarpetas en `Assets/_Project/` y configuración masiva de assets Pixel Art (PPU 16, Point Filter, sin compresión).
  * Implementación de `WaypointPath.cs` para serializar puntos de ruta y visualizarlos mediante Gizmos en el editor.
  * Implementación de `EnemyMovement.cs` con movimiento rectilíneo (`Vector3.MoveTowards`), orientación de sprite dinámica mediante `flipX` y daño al Monolito al finalizar el camino.
  * Generación del prefab `Enemy_Human_Basic` en `Assets/_Project/Prefabs/Enemies/`.
  * Creación de `EnemySpawner.cs` con instanciación periódica tipada e inyección de dependencias de la ruta sin búsquedas en ejecución.
  * Desarrollo de `BaseHealth.cs` con patrón de instancia y eventos desacoplados (`Action<int, int>`), junto a `BaseHealthUI.cs` para refresco reactivo de TextMeshPro.
  * Construcción del sistema de defensa básico: `Tower.cs` (detección mediante `Physics2D.OverlapCircleNonAlloc` sin recolección de basura) y `Projectile.cs` (persecución guiada y colisión).
* **Problemas surgidos:** Ninguno
* **Decisiones de diseño:** Ninguna

### 2026-11-10

* **Qué se ha hecho:**
  * Implementación de `EnemyHealthBar.cs` para el control reactivo del estado de salud sobre los enemigos mediante eventos (`OnHealthChanged`), desacoplado de ciclos `Update`.
  * Creación y configuración de un `Canvas` en modo World Space dentro del prefab `Enemy_Human_Basic`, eliminando componentes no requeridos (`GraphicRaycaster`) para optimizar el rendimiento.
  * Configuración y depuración visual de un `Slider` para representar la salud: supresión de la textura redondeada por defecto (`UISprite`), corrección de márgenes y desfases (*offsets*) en `Fill Area`, y ajuste de la jerarquía visual del fondo rojo (`Background`) y relleno verde (`Fill`).
  * Implementación de autoenlace defensivo de componentes y asignación de rangos enteros directos (`minValue = 0`, `maxValue = maxHealth`) para evitar problemas de precisión en decimales.
  * Implementación de `EconomyManager.cs` bajo patrón Singleton para la gestión de recursos (oro), control de transacciones (`CanAfford`, `SpendGold`) y disparo del evento reactivo `OnGoldChanged`.
  * Modificación de `EnemyHealth.cs` con el campo `goldReward` y llamada a `AddGold` al morir en combate, diferenciando la baja por defensas de la llegada al final del trayecto.
  * Implementación de `EconomyUI.cs` vinculado a TextMeshPro en el Canvas para la actualización reactiva del contador de oro en base a eventos, sin sobrecarga en `Update`.
* **Problemas surgidos:** Dificultad con la barra de vida para que apareciese como quería.
* **Decisiones de diseño:** Los enemigos no otorgan oro al alcanzar el Monolito, únicamente al ser destruidos por las defensas.

### 2026-11-13

* **Qué se ha hecho:**
  * Implementación de `WaveManager.cs` bajo patrón Singleton para el control secuencial de oleadas, gestión de intervalos de descanso (`timeBetweenWaves`) y máquina de estados (`WaveState`).
  * Definición de la clase serializable `Wave` para configurar individualmente tipo de enemigo, volumen por oleada y cadencia de spawn desde el Inspector.
  * Modificación de `EnemyHealth.cs` y `EnemyMovement.cs` para notificar al `WaveManager` la baja de enemigos activos tanto por combate como por llegada a la meta.
  * Implementación de `WaveUI.cs` para el refresco reactivo en TextMeshPro del número de oleada, cuenta atrás de descanso y fin de partida sin uso de `Update`.
  * Implementación de `BuildManager.cs` bajo patrón Singleton para gestionar el plano de torre seleccionada (`TowerBlueprint`), validar costes con `EconomyManager` e instanciar defensas en el mapa.
  * Implementación de `TowerSlot.cs` para casillas de invocación interactivas mediante eventos de ratón (`OnMouseEnter`, `OnMouseExit`, `OnMouseDown`), con feedback visual dinámico según disponibilidad de oro y bloqueo de casillas ocupadas.
  * Conversión de `Tower_Basic` y `TowerSlot` en prefabs reutilizables dentro de `Assets/_Project/Prefabs/Combat/`.
  * Implementación de `GameManager.cs` bajo patrón Singleton con máquina de estados (`Playing`, `Victory`, `Defeat`), conectado por eventos a `BaseHealth` y `WaveManager` para detectar el fin de partida y gestionar el reinicio limpio de la escena.
  * Implementación de `GameEndUI.cs` para mostrar de forma reactiva los paneles de Victoria y Derrota y enlazar los botones de reinicio sin consultas en `Update`.
  * Creación y configuración en `MainCanvas` de los paneles `Panel_Victory` y `Panel_Defeat` con bloqueo de raycast sobre el tablero de juego.
* **Problemas surgidos:** Me ocurría un error por intentar entrar a una propiedad privada.
* **Decisiones de diseño:**
  * Se establece una fase de preparación temporal fija entre rondas para dar margen al jugador a recuperarse y planificar defensas antes de la siguiente oleada.
  * Se ha implementado feedback cromático al pasar el cursor sobre cada casilla (verde si hay oro suficiente, rojo si falta oro) y bloqueo contra clics atravesando la interfaz de usuario (`IsPointerOverGameObject`).
  * Al alcanzarse la victoria o la derrota se pausa la simulación (`Time.timeScale = 0f`) y se bloquean los clics sobre las casillas del mapa, restableciendo la escala de tiempo de forma segura al reiniciar la escena.

### 2026-11-16

* **Qué se ha hecho:**
  * Reconstrucción de `MainCanvas` tras una eliminación accidental en la escena y conversión a Prefab de respaldo en `Assets/_Project/Prefabs/UI/MainCanvas.prefab` para evitar futuras pérdidas de configuración.
  * Creación de los paneles contenedores `Panel_LeftHUD` y `Panel_RightHUD` con estilo oscuro tipo cartel para mejorar el contraste y legibilidad de los contadores de vida, oro y oleadas sobre el terreno.
  * Actualización integral de las secciones técnicas y de diseño del GDD (secciones 7, 8, 9, 10, 12 y 15) reflejando la arquitectura actual del proyecto.
  * Corrección de capas de renderizado (`Sorting Layers`: `Default`, `Gameplay`, `UI_World`) y coordenada `Z = 0` para evitar que las tropas queden ocultas bajo las baldosas del terreno o el camino.
  * Refactorización de `WaveManager.cs` incorporando grupos serializados (`EnemyGroup`) ejecutados mediante corrutinas concurrentes (`activeSpawnRoutines`) para intercalar distintos tipos de enemigos simultáneamente dentro de una misma oleada.
  * Creación de las variantes de enemigos `Enemy_Human_Fast` (explorador rápido de baja salud) y `Enemy_Human_Tank` (caballero blindado lento de alta resistencia y recompensa).
  * Ampliación de `BuildManager.cs` para soportar un catálogo serializado de torres (`availableTowers`), selección por índice (`SelectTowerByIndex`) y notificación mediante el evento `OnSelectedTowerChanged`.
  * Implementación de `TowerSelectorUI.cs` para gestionar de forma reactiva la barra inferior de selección de esbirros en `MainCanvas`, actualizando costes y resaltado visual sin consultas en `Update`.
  * Creación de dos nuevas variantes de torres y proyectiles en `Assets/_Project/Prefabs/Combat/`: `Tower_Fast` (largo alcance y alta cadencia) y `Tower_Heavy` (alto daño de impacto contra blindados).
  * Ajuste de recorte y pivote de sprites compuestos en el Sprite Editor (gólem pesado y lobo rápido) para corregir cortes laterales y descentrados.
  * Implementación de `FreeBuildController.cs` con ajuste automático a cuadrícula (`SnapToGrid`) y ampliación de `BuildManager.cs` (`BuildTowerAtPosition`) para permitir la colocación de torres encajadas en cualquier baldosa válida del terreno (`1x1` unidades) mediante validación física (`Physics2D.OverlapCircle`) sobre capas bloqueadas (`BlockedZone` y `Towers`).
  * Alineación de todas las baldosas del mapa a coordenadas enteras (`Edit -> Snap All Axes`) e incorporación de indicador visual dinámico bajo el cursor que ilumina la casilla en verde o rojo según validez y saldo disponible.
* **Problemas surgidos:**
  * Eliminación accidental del `MainCanvas` durante ajustes de escena, solucionado estandarizando su guardado como Prefab.
  * Las tropas quedaban renderizadas por debajo del suelo y del camino; se solucionó separando las capas `Default` y `Gameplay` y forzando `Z = 0` en el punto de aparición.
  * Los sprites de mayor tamaño (`32x32` o `48x32`) aparecían cortados o descentrados al haberse recortado en cuadrícula fija de `16x16`; se resolvió ajustando sus rectángulos y pivotes en el Sprite Editor.
  * El nuevo sistema de entrada de Unity 6 bloqueaba `Input.mousePosition` inicialmente, y las baldosas del mapa presentaban desfases decimales; se resolvió activando `Active Input Handling: Both`, encajando el mapa a la cuadrícula (`Snap All Axes`) e integrando `SnapToGrid` en `FreeBuildController.cs`.
* **Decisiones de diseño:**
  * Se añaden fondos tipo estandarte/cartel bajo los textos del HUD superior para garantizar su lectura independientemente del color del terreno subyacente.
  * Se adopta un sistema de oleadas mixtas 100% prefijadas y deterministas con grupos concurrentes para permitir al jugador aprender los patrones de ataque y planificar sus defensas de forma estratégica.
  * Se establece un triángulo táctico entre defensas (equilibrada, rápida de largo alcance y pesada de alto daño) para responder a los tres arquetipos de enemigos en las oleadas mixtas.
  * Se sustituyen los pedestales fijos (`TowerSlot`) por construcción libre con ajuste a cuadrícula (*Grid Snapping*) en todo el terreno adyacente al camino, combinando la libertad táctica de *Bloons TD* con la precisión visual de casillas.

### 2026-11-17

* **Qué se ha hecho:**
  * Implementación de `RuneForgeManager.cs` bajo patrón Singleton para generar secuencias rúnicas aleatorias (`Q`, `W`, `E`, `R`) temporizadas (`5.5s`), otorgar recursos extra al completarlas en `EconomyManager` (`8` recursos) y aplicar penalización de bloqueo (`2.5s`) ante pulsaciones erróneas.
  * Implementación de `RuneForgeUI.cs` para renderizar de forma reactiva (sin uso de `Update`) el panel lateral de runas, colores elementales, barra de tiempo y estados de bloqueo.
  * Montaje de `Panel_RuneForge` en la zona superior-media derecha de `MainCanvas` (debajo de `Panel_RightHUD`) para no ocultar el Monolito situado en el centro-derecha del escenario, y guardado en el Prefab de interfaz.
  * Nivelación integral del Nivel 1 adaptada al mapa en serpentina (`20x12`): reducción de salud del Monolito a `10 PV`, ajuste del oro inicial a `85`, calibración de estadísticas de las 3 torres y los 3 enemigos, reducción de recompensas por baja (`5`, `4` y `15` recursos) y reestructuración de las 4 oleadas en `WaveManager` con tanques en vanguardia seguidos de pelotones rápidos.
* **Problemas surgidos:**
  * Desajuste inicial de centrado en las etiquetas `Text (TMP)` dentro de los contenedores de runas con `Horizontal Layout Group`, corregido estirando sus anclas al contenedor padre y centrando la alineación en TextMeshPro.
  * El panel de runas colocado inicialmente en el centro-derecha tapaba el Monolito; se reubicó debajo del panel de oleadas.
  * En las pruebas de nivelación, los tanques quedaban rezagados al salir detrás de los enemigos rápidos y el exceso de oro por baja restaba protagonismo a las runas; se resolvió invirtiendo el orden de salida en las oleadas 3 y 4 y recortando las recompensas por enemigo.
* **Decisiones de diseño:**
  * Si el temporizador de una secuencia rúnica expira sin completarse, se genera una nueva secuencia sin bloquear el panel, reservando el bloqueo de 2.5 segundos exclusivamente para fallos de pulsación activa (`Q-W-E-R`).
  * En las oleadas avanzadas, los caballeros pesados salen en primer lugar (`Delay 0`) para absorber el fuego de las torres con *Target Lock* mientras los exploradores rápidos los alcanzan y adelantan en la zona central del recorrido.
  * Se reducen las recompensas económicas por baja (`5`, `4` y `15`) para que la resolución activa de runas sea indispensable para financiar las defensas de la oleada final.

### 2026-11-30

* **Qué se ha hecho:**
  * Ampliación de `GameManager.cs` incorporando el estado `Paused`, lectura de teclas `Escape` y `P` mediante `UnityEngine.InputSystem.Keyboard`, evento `OnPauseChanged` y carga segura de la escena `MainMenu` restableciendo `Time.timeScale`.
  * Actualización de `GameEndUI.cs` para integrar botones de retorno al `Menú Principal` tanto en `Panel_Victory` como en `Panel_Defeat`.
  * Implementación de `PauseUI.cs` para controlar de forma reactiva el panel de pausa en partida (`Panel_Pause`) y su botón de acceso en el HUD (`Btn_HudPause`).
  * Implementación de `MainMenuUI.cs` y creación de la escena `MainMenu.unity` con botones de jugar, panel de controles y salida, registrando ambas escenas en `Build Profiles`.
  * Revisión y depuración de `Docs/GDD.md` eliminando duplicados en la sección de HUD y actualizando el diagrama de flujo de pantallas.
  * Ampliación de `Tower.cs` y `Projectile.cs` para soportar progresión de niveles (hasta nivel 3), escalado de alcance, cadencia y daño extra, cálculo de coste incremental de mejora y reembolso del 70% al vender.
  * Implementación de `TowerRangeIndicator.cs` (`LineRenderer` con array preasignado) y `TowerSelectionManager.cs` para inspeccionar torres colocadas en el tablero.
  * Migración de `FreeBuildController.cs` al nuevo `UnityEngine.InputSystem` (`Mouse.current`) e integración de selección de torres con clic izquierdo y cancelación con clic derecho o `Escape` (coordinado con `GameManager.cs`).
  * Implementación de `TowerActionUI.cs` y montaje de `Panel_TowerInspector` en `MainCanvas` para gestionar mejoras y ventas de forma reactiva.
* **Problemas surgidos:** Posible conflicto entre la tecla `Escape` para cerrar la inspección de una torre y `Escape` para abrir el menú de pausa; se resolvió dando prioridad a `TowerSelectionManager.DeselectTower()` en `GameManager.Update()`.
* **Decisiones de diseño:**
  * Se centraliza el control de pausa en `GameManager` mediante máquina de estados para impedir que el menú de pausa se superponga a las pantallas de Victoria o Derrota y para bloquear automáticamente la interacción con el tablero y las runas mientras el juego está pausado.
  * Se adelanta la mecánica de mejora y venta de torres al Nivel 1 para enriquecer las decisiones tácticas del jugador con la economía ajustada por runas, devolviendo el 70% de la inversión total (coste base más mejoras) al vender una unidad.

### 2026-12-01

* **Qué se ha hecho:**
  * Implementación de `TimedEffect.cs` y ampliación de `Projectile.cs` para instanciar destellos mágicos de impacto (`VFX_HitMagic`) procedentes de *Pixel Magic Sprite Effects*.
  * Implementación de `EnemyHitFlash.cs` en los prefabs de enemigos para generar parpadeo visual al recibir daño reutilizando un `WaitForSeconds` cacheado.
  * Implementación de `FloatingText.cs` y `GameFeelManager.cs`, junto al prefab en espacio de mundo `FloatingTextPopup` y el efecto de invocación `VFX_SummonDark`, para proporcionar feedback visual al construir, mejorar torres y completar secuencias rúnicas.
  * Ampliación de `TimedEffect.cs` y `Projectile.cs` para que los efectos de impacto sigan el desplazamiento del enemigo golpeado (`followTarget`) centrados en el torso (`followOffset`), y creación de animación fotograma a fotograma (`Animator` sin bucle) para el efecto de invocación `VFX_SummonDark`.
  * Actualización de `Tower.cs` para orientar horizontalmente (`flipX`) a los esbirros hacia su objetivo activo y soporte preparado para animaciones de ataque.
  * Actualización de las secciones 12, 14 y 16 de `Docs/GDD.md`.
* **Problemas surgidos:** **Oclusión bidireccional entre torres y enemigos (Y-Sorting):** Al usar una capa fija superior para las torres, los enemigos que pasaban por debajo quedaban ocultos tras la base de la torre. Se solucionó configurando `Transparency Sort Mode: Custom Axis (0, 1, 0)` en el asset `Renderer2D` de URP e igualando el `Order in Layer` (`2`) en la capa `Gameplay` para torres, enemigos y el Monolito.
* **Decisiones de diseño:** Se completan todos los sistemas transversales de *game feel* en la escena y prefabs del Nivel 1 antes de duplicar la estructura base hacia los Niveles 2 y 3, evitando duplicar configuración manual en múltiples escenas.

### 2026-12-04

* **Qué se ha hecho:**
  * Ajuste del encuadre de `Main Camera` (`Orthographic Size` y desplazamiento vertical en Y) y ampliación de márgenes de terreno para evitar que `Panel_BottomHUD` cubra los tramos inferiores del sendero sin alterar las coordenadas del tablero ni la interfaz.
  * Incorporación de etiquetas descriptivas en `Panel_RuneForge` y `Panel_BottomHUD` para clarificar los controles de teclado y ratón durante el combate.
  * Ampliación de `GameManager.cs` con el estado `GameState.Intro` (`BeginIntro` / `EndIntro`) e implementación de `LevelIntroUI.cs` y `Panel_LevelIntro` en `MainCanvas` para mostrar la historia y mecánicas al inicio de cada nivel.
  * Incorporación de textos narrativos de desenlace en `Panel_Victory` y `Panel_Defeat` y actualización del Prefab `MainCanvas`.
* **Problemas surgidos:** Los tramos inferiores del camino quedaban parcialmente tapados por la barra inferior de selección de torres; se resolvió alejando ligeramente el zoom ortográfico de la cámara y desplazando su eje Y sin necesidad de modificar el mapa ni los waypoints.
* **Decisiones de diseño:** Se unifica la introducción narrativa y la guía rápida de controles en un único panel modal previo a la primera oleada configurable por escena, evitando tutoriales intrusivos paso a paso.

### 2026-12-11

* **Qué se ha hecho:**
  * Implementación de animaciones de caminata en bucle (`Animator` + clips en `Assets/_Project/Animations/Enemies/`) para los tres prefabs de tropas humanas (`Enemy_Human_Basic`, `Enemy_Human_Fast` y `Enemy_Human_Tank`), ajustando su `Speed` según la velocidad de desplazamiento y unificando el pivote en `Bottom`.
  * Incorporación de transición secuencial entre escenas (`nextLevelSceneName` y `Btn_VictoryNext`) en `GameManager.cs` y `GameEndUI.cs`, y creación de la escena `Level_02` registrada en *Build Profiles* con dos rutas independientes (`WaypointPath_North` y `WaypointPath_South`) y 5 oleadas simultáneas.
  * Ampliación de `WaveManager.cs` con `overridePath` opcional por `EnemyGroup` para lanzar enemigos por múltiples caminos manteniendo retrocompatibilidad con el Nivel 1.
  * Ampliación de `EnemyMovement.cs` con ralentización temporal (`ApplySlow`) y tinte visual de congelación.
  * Migración de `RuneForgeManager.cs` al *New Input System* (`Keyboard.current`) y ampliación de la Forja de Runas a 5 teclas en `Level_02` (añadiendo la 5ª casilla al Prefab `MainCanvas` con ocultado automático en `Level_01` mediante `RuneForgeUI`).
  * Implementación de `ActiveAbilityManager.cs`, `ActiveAbilityUI.cs`, `AbilityTargetIndicator` y `VFX_IceNova` (`Nova de Hielo` en tecla `1` y `Tormenta Ígnea` en tecla `2`), integrando `Panel_Abilities` en la esquina inferior derecha del HUD (ambas bloqueadas en Nivel 1 y `Nova de Hielo` desbloqueada en Nivel 2).
* **Problemas surgidos:**
  * Al arrastrar fotogramas directamente sobre un Prefab enemigo se sobrescribieron componentes; se restauró el Prefab y se adoptó el flujo limpio de generar el `AnimatorController` fuera del Prefab y asignarlo después.
  * `Enemy_Human_Fast` y `Enemy_Human_Tank` tenían el pivote de sus fotogramas en `Center`; se corrigió a `Bottom` en el *Sprite Editor*.
  * Las opciones de relleno radial (`Image Type: Filled`) no aparecían en `Img_Cooldown` hasta asignar un sprite base en `Source Image`, y el 5º hueco de runas permanecía visible en Nivel 1 hasta guardar correctamente los cambios en el Prefab `MainCanvas`.
* **Decisiones de diseño:**
  * Se dejan los acabados decorativos de mapas, el cambio visual de enemigos por nivel y las animaciones de muerte para la fase final de pulido, priorizando cerrar primero la estructura jugable y mecánicas de los tres niveles.
  * Se mantiene visible el panel de habilidades bloqueadas desde el Nivel 1 para anticipar la progresión al jugador y reutilizar el mismo Prefab `MainCanvas` en todas las escenas.

### 2026-12-15

* **Qué se ha hecho:**
  * Resolución del conflicto de entrada entre habilidades activas y colocación de torres: se añadió `IsBlockingPointerInput` con registro de fotograma (`Time.frameCount`) en `ActiveAbilityManager.cs` y comprobación preventiva en `FreeBuildController.cs` para evitar construir torres accidentalmente al lanzar o cancelar una habilidad.
  * Creación y registro en *Build Profiles* de la escena final **`Level_03`** enlazada desde `Level_02`, con diseño de mapa híbrido de tres frentes: cruce central en "X" (`WaypointPath_North` y `WaypointPath_South`) atravesado por una avenida central recta (`WaypointPath_Center`) en la capa `BlockedZone`.
  * Activación de la segunda habilidad activa (**Tormenta Ígnea**, tecla `2`) en `Level_03` junto a su prefab visual `VFX_Firestorm`, y configuración de sus textos narrativos en `LevelIntroUI`, `Panel_Victory` y `Panel_Defeat`.
  * Creación del jefe final **`Enemy_Human_Boss` (Comandante Real)** con mayor escala, `90` PV y daño letal (`10`) al Monolito, e implementación de las `6` oleadas de triple frente en `WaveManager`.
  * Ampliación de la **Forja de Runas** a **`6` teclas** en `Level_03` (añadiendo la 6ª casilla al Prefab `MainCanvas` con ocultado automático en los Niveles 1 y 2 mediante `RuneForgeUI` para mantener la progresión 4 $\rightarrow$ 5 $\rightarrow$ 6 runas).
  * Implementación del sistema de desbloqueo progresivo de niveles (`LevelProgress.cs` + registro automático en `GameManager.TriggerVictory`) y del selector modal de campaña (`LevelSelectUI.cs` y `Panel_LevelSelect`) en `MainMenu`, actualizando también la pantalla de Controles con las teclas `1` y `2`.
  * Implementación de una pausa de recarga de `2` segundos (`completionCooldown`) tras completar secuencias en `RuneForgeManager.cs` y estado visual verde en `RuneForgeUI.cs` para equilibrar el flujo de oro.
  * Ampliación de `WaveManager.cs` y creación de `EarlyWaveButtonUI.cs` (`Btn_CallWaveEarly`): reducción del descanso entre oleadas a `3` segundos y llamada anticipada disponible desde el `75%` de la oleada activa con recompensa de oro decreciente hasta `0` y soporte para oleadas solapadas.
  * Implementación del límite progresivo de esbirros (`6 / 8 / 10`) en `BuildManager.cs` con liberación automática al vender desde `TowerSelectionManager.cs`, contador `Panel_TowerLimit` a la derecha de `Panel_BottomHUD` y panel bloqueante `Panel_MaxTowers` al llegar al tope.
  * Implementación de `BuildHudInfoUI.cs` y `TowerButtonHover.cs` para mostrar dinámicamente el coste y rol de cada torre en `Txt_BuildHint` al seleccionarla o pasar el ratón por encima, dejando preparado el campo `isUnlocked` para futuras torres desbloqueables.
* **Problemas surgidos:**
  * Al hacer clic izquierdo para lanzar *Nova de Hielo* sobre terreno construible, `FreeBuildController` procesaba el mismo clic en ese fotograma y colocaba una torre; se solucionó bloqueando la lectura del puntero durante el modo apuntado y el fotograma de disparo.
  * El botón `Jugar` del menú principal cargaba directamente el Nivel 1; se desvinculó su acción directa para que despliegue el selector modal de niveles con bloqueo progresivo.
  * Al empezar `Level_01`, `Panel_MaxTowers` aparecía visible por un *override* sin actualizar en `BuildHudInfoUI` y todas las torres mostraban la descripción genérica hasta configurar `shortDescription` en el `BuildManager` de cada escena.
* **Decisiones de diseño:**
  * Se optó por un mapa híbrido en el Nivel 3 (cruce en X + carril central recto exclusivo para tanques y el Comandante Real) para diferenciar tácticamente el asedio final y potenciar la combinación de *Nova de Hielo* y *Tormenta Ígnea* en el cruce.
  * Se escaló la secuencia de la Forja de Runas de forma progresiva por nivel (4 teclas en Nivel 1, 5 en Nivel 2 y 6 en Nivel 3) y se añadieron atajos de depuración (`F9`/`F10`) en `MainMenu` para facilitar las pruebas y demostración de cualquier nivel.
  * Se mantiene el tamaño de mapa actual (~14×23 casillas) al resultar óptimo para pantalla fija sin movimiento de cámara, controlando el exceso de torres mediante el límite de capacidad arcana (`6 / 8 / 10`), la recarga de runas y futuros obstáculos decorativos en `BlockedZone`.
  * Se descarta introducir múltiples ventanas de tutorial dentro del Nivel 1 para no cortar el ritmo de juego, priorizando la ayuda viva en `Txt_BuildHint` y reservando los desbloqueos de nuevas torres para los saltos a los Niveles 2 y 3.

### 2026-12-18

* **Qué se ha hecho:**
  * Configuración completa del proyecto en entorno portátil mediante clonado del repositorio Git y eliminación del aviso de deprecación de `Input Manager` activando exclusivamente `Input System Package (New)` en *Project Settings* y verificando `InputSystemUIInputModule` en todas las escenas.
  * Implementación del sistema de quemadura en el tiempo (`ApplyBurn`) en `EnemyHealth.cs` y combinación de tintes visuales (hielo + fuego simultáneos) en `EnemyMovement.cs`.
  * Ampliación de `Projectile.cs` con efectos opcionales de ralentización y quemadura, además de rotación direccional física hacia el objetivo (`rotateTowardsTarget` y `rotationAngleOffset`) para el nuevo proyectil de viento.
  * Creación de los dos nuevos esbirros desbloqueables (**Glacial** en `Level_02` e **Ígneo** en `Level_03`), reasignando la torre de fuego anterior al rol Ígneo y creando el nuevo esbirro Básico de viento.
  * Adaptación de `TowerSelectorUI.cs` y `Panel_BottomHUD` en el Prefab `MainCanvas` para mostrar los 5 esbirros en formato compacto con bloqueo visual progresivo (`Panel_Lock`) y actualización de los textos informativos en `LevelIntroUI` de los tres niveles.
* **Problemas surgidos:**
  * El nuevo proyectil direccional de viento no orientaba la punta hacia su objetivo; se añadió rotación opcional en `Projectile.cs` con desplazamiento angular configurable.
  * `Panel_BottomHUD` no aplicaba textos ni colores en `Level_03` por desincronización de *overrides* respecto al Prefab `MainCanvas`.
* **Decisiones de diseño:**
  * Se reserva la creación de las animaciones de impacto del nuevo esbirro Básico (viento) y del esbirro Glacial para la fase de pulido visual y animaciones, manteniendo el foco en cerrar primero las mecánicas y unidades de la campaña.
  * Se mantiene visible el catálogo completo de 5 esbirros desde el Nivel 1 con candados visuales para conservar coherencia con `Panel_Abilities` y comunicar la progresión al jugador.

### 2026-12-29

* **Qué se ha hecho:**
  * Auditoría y selección definitiva de sprites de tropas humanas procedentes de *16x16 Free NPC Pack* y *Enchanted Forest Characters* (Superdark) para diferenciar visualmente las tres fases de la campaña manteniendo la lectura de roles por silueta y color.
  * Configuración de importación Pixel Art (`16 PPU`, `Point Filter`, sin compresión y pivote unificado en `Bottom`) y generación de 6 nuevos clips de caminata en bucle con sus respectivos `AnimatorController` en `Assets/_Project/Animations/Enemies/`.
  * Creación de 6 nuevos prefabs de enemigos en `Assets/_Project/Prefabs/Enemies/` completando el plantel de 10 variantes: **Milicia rural** en `Level_01` (añadiendo `Enemy_Human_Tank_L1` como Herrero), **Ejército regular** en `Level_02` (`Enemy_Human_Basic_L2` Soldado de acero y `Enemy_Human_Fast_L2` Cazador encapuchado junto al `Enemy_Human_Tank` blindado) y **Guardia Real** en `Level_03` (`Enemy_Human_Basic_L3` Caballero de capa roja, `Enemy_Human_Fast_L3` Caballero ligero verde y `Enemy_Human_Tank_L3` Caballero gigante de capa roja, liderados por `Enemy_Human_Boss` con armadura dorada).
  * Sustitución de los prefabs asignados en cada `EnemyGroup` del componente `WaveManager` en las escenas `Level_01`, `Level_02` y `Level_03`.
  * Mejora en `Projectile.cs` para cachear el `Collider2D` del objetivo en `SetTarget()` y apuntar dinámicamente al centro del torso (`bounds.center`) en `FixedUpdate`, reajustando el `Offset Y` de los `CircleCollider2D` y la altura de las barras de vida en los prefabs de enemigos.
  * Verificación en Play Mode del comportamiento de los 10 prefabs de enemigos, las barras de vida sobre la cabeza y el impacto de proyectiles al centro del torso en los tres niveles.
  * Configuración del encuadre fijo en `1920x1080` (`16:9`) y modo *Play Maximized* en el entorno portátil para previsualizar el mapa sin deformaciones respecto a `Main Camera`.
  * Primera pasada de decoración y colocación de obstáculos estratégicos en `Level_01` con assets de Pipoya: perímetro boscoso de encuadre, rocas y troncos en la capa `BlockedZone` para restringir casillas construibles y detalles de flores sin colisión en el terreno transitable/construible.
* **Problemas surgidos:**
  * En la primera prueba en Play Mode, la barra de vida aparecía en medio del sprite de los nuevos enemigos porque varios fotogramas de los spritesheets conservaban el pivote en `Center` en lugar de `Bottom`; se corrigió en el *Sprite Editor* y se reajustó el `Canvas` de vida.
  * Al usar pivote `Bottom`, los proyectiles apuntaban a los pies (`target.position`); se resolvió apuntando al centro del `Collider2D` cacheado en `Projectile.cs` manteniendo cero asignaciones en `FixedUpdate`.
  * En la pantalla del portátil, la ventana *Game* en `Free Aspect` estrechaba la vista y alteraba el área visible del mapa respecto a la cámara; se resolvió fijando la resolución en `1920x1080` (`16:9`).
  * Al probar inicialmente un `Grid` con `Tilemap` para decorar `Level_01`, arrastrar objetos individuales dentro del `Tilemap` no aplicaba ajuste automático de `1x1`; se descartó mezclar sistemas y se activó *Grid Snapping* (`1x1`) en la ventana *Scene* siguiendo el formato original del mapa.
  * Durante la revisión visual de `Level_01` se detectaron detalles pendientes para la siguiente sesión: texturas de Pipoya con filtrado borroso, ligera sobrecarga de árboles en el interior de la serpentina, bajo contraste del texto `Txt_Wave` y botones intermedios de `Panel_BottomHUD` sin texto visible.
* **Decisiones de diseño:**
  * Se descartan los sprites con proporciones distintas al estándar del resto del plantel (personajes de cabeza sobredimensionada) y civiles sin perfil combatiente para preservar la coherencia visual.
  * Se mantiene una identidad cromática y de silueta constante por rol en los tres niveles (tonos verdes para exploradores rápidos y mayor corpulencia/armadura para tanques), escalando el equipamiento de tela y cuero (Nivel 1) a acero (Nivel 2) y capas rojas con armadura dorada (Nivel 3).
  * Se mantiene el montaje de decoración por objetos individuales con *Grid Snapping* (`1x1`), separados en elementos puramente visuales sin colisión (`Default`) y obstáculos sólidos en capa `BlockedZone`, para conservar coherencia con el resto del escenario sin rehacer los mapas sobre `Tilemaps`.

### 2026-12-30

* **Qué se ha hecho:**
  * Corrección de los problemas visuales de interfaz detectados en la sesión anterior: aumento de contraste de `Txt_Wave` (azul claro legible sobre el cartel oscuro) y recuperación de los textos en los botones intermedios (`Rapido` y `Fuerte`) de `Panel_BottomHUD`.
  * Rediseño completo y cierre decorativo de `Level_01` utilizando `16x16 Dungeon Tileset II` (0x72): suelo construible en losas lisas, camino en contraste marrón oscuro, muros perimetrales y zonas vacías encuadrando el HUD, fuentes de agua azul como punto focal y obstáculos sólidos con `BoxCollider2D` en `BlockedZone` (columnas, trampas de cuatro agujeros, hoyos y grietas grandes).
  * Reubicación del Monolito fuera del borde derecho de `Level_01` para representar la fuga de los invasores hacia el interior del santuario en lugar de desaparecer en mitad de la sala.
  * Ajuste del orden de renderizado en las columnas frontales de entrada y salida (`Gameplay` con `Order in Layer` `3` en columnas y `4` en muros inferiores) para permitir el paso de tropas tras los pilares sin atravesar muros.
  * Restauración del objeto `PlacementIndicator` en `FreeBuildController` (`Gameplay`, `Order in Layer: 1`) y suavizado de la opacidad (*Alpha*) de los colores verde y rojo sobre piedra oscura.
  * Primera pasada estructural de `Level_02` en estilo cripta con `0x72`: silueta recortada de muros y vacíos en torno al HUD, bloques interiores de ladrillo, hoyo central, columnas y desagües de veneno verde (`wall_goo`) para diferenciar la ambientación respecto al Nivel 1.
* **Problemas surgidos:**
  * El contraste estilístico entre el sombreado suave sin bordes de Pipoya y el contorno negro duro de Superdark/0x72 resultaba demasiado acusado incluso tras probar tintes de color; se descartó Pipoya en favor de `0x72`.
  * Las columnas de entrada y salida quedaban por debajo de los enemigos y, al subirlas de capa, se dibujaban por encima de los muros inferiores; se resolvió escalonando `Order in Layer` (`2 -> 3 -> 4`) dentro de `Gameplay`.
  * Al rehacer el suelo de `Level_01` desapareció la referencia `Placement Indicator` de `FreeBuildController`, y al restaurarlo los tonos verde/rojo resultaban demasiado intensos; se reasignó y se bajó el *Alpha* en el Inspector.
* **Decisiones de diseño:**
  * Se adopta `16x16 Dungeon Tileset II` (0x72) para toda la campaña, reorientando la ambientación de pradera abierta a **ruinas, criptas y santuario oscuro**, diferenciando los tres niveles mediante arquitectura y elementos temáticos (agua azul en Nivel 1 $\rightarrow$ veneno verde en Nivel 2 $\rightarrow$ lava roja en Nivel 3).
  * Se mantiene íntegro el plantel de 10 prefabs humanos ya montado integrándolo en la narrativa de mazmorra: milicia local explorando la entrada de las ruinas (Nivel 1), ejército regular bajando a las criptas (Nivel 2) y Guardia Real asaltando el santuario final (Nivel 3).
  * Se utilizan grietas grandes, hoyos, trampas de cuatro agujeros y columnas en `BlockedZone` sobre losas lisas para restringir zonas de invocación sin saturar el escenario con exceso de mobiliario.

### AAAA-MM-DD

* **Qué se ha hecho:**
* **Problemas surgidos:**
* **Decisiones de diseño:**

## 17. Pruebas con jugadores

### Prueba 1

* **Tester y versión:**
* **Observaciones:**
* **Cambios realizados:**

### Prueba 2

* **Tester y versión:**
* **Observaciones:**
* **Cambios realizados:**

### Prueba 3

* **Tester y versión:**
* **Observaciones:**
* **Cambios realizados:**

## 18. Postmortem

### Aspectos positivos

### Dificultades y recortes

### Diferencias con la idea original

### Aprendizajes

### Conclusiones