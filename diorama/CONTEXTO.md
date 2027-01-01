# Arquitectura del proyecto «diorama» (Unity)

Descripción a 1 de enero de 2027.

## Visión general

El proyecto separa dos capas. El código del juego (`Rossogames.*`, en `Assets/Scripts`) está organizado por funcionalidad. Debajo está el SDK `com.rossogames.rossoforge-sdk` (`Rossoforge.*`), que aporta la infraestructura: locator de servicios, eventos, máquina de estados, popups, pool, escenas, audio, tiempo y persistencia.

```
Componentes de escena y UI   (LevelController, CameraController, Presenters, HUD)
            |
Servicios del juego          (Gameplay, Level, Camera, Raycast, Currency)
Servicios de soporte         (Inputs, SceneFlow, PopupFlow, Settings, Progression)
            |
Servicios del SDK            (Event, Scene, Pool, Popup, Audio, TimeFlow)
```

## Arranque y ciclo de vida

`Boot` es la raíz de composición. En `Awake` crea un `DefaultServiceLocator`, registra los servicios del SDK, los de soporte y los del juego, y llama a `ServiceLocator.Initialize()`. En `Start` carga el menú principal.

Cada servicio se registra por su interfaz y recibe su configuración por constructor, como un ScriptableObject `*DataService`. Sus dependencias las obtiene en `Initialize()`, cuando ya están todos registrados. El locator inicializa y actualiza los servicios según implementen `IInitializable`, `IUpdatable`, `IFixedUpdatable` o `ILateUpdatable`, en orden de registro. Los componentes `ServiceUpdater`, `ServiceFixedUpdater` y `ServiceLateUpdater` conectan ese ciclo con Unity.

## Comunicación

- **Llamadas directas:** los consumidores piden la interfaz al `ServiceLocator`.
- **Eventos:** `EventService` mantiene un `EventBus<T>` por tipo. El envío es síncrono y cada listener se registra una sola vez (`HashSet`). Ejemplos: `PauseInputPressedEvent`, `CancelInputPressedEvent`, `LevelLoadedEvent`, `GameplayPhaseChangedEvent` y `CurrencyAmountChangedEvent`.
- **Asincronía:** `Awaitable` coordina escenas, transiciones, popups y cambios de fase.

## Gameplay

`GameplayService` es el coordinador de la partida. Posee `GameplayStateMachine`, que crea una sola instancia de cada fase. Las fases heredan de `GameplayBasePhase` y reciben un `DataBehaviour` con su configuración (por ejemplo, si permiten pausa).

El ciclo es `StandBy -> LevelLoad -> Exploration -> LevelUnload -> StandBy`:

1. `StartGameplay` registra los listeners, pasa a `LevelLoad` y carga la escena de juego.
2. `LevelController` pide cargar el nivel.
3. `LevelLoadedEvent` llega a `GameplayService`, que lo delega en la fase actual, y `LevelLoad` pasa a `Exploration`.
4. Al pausar se detiene el tiempo y se abre el popup. Continuar lo reanuda.
5. Volver al menú pasa a `LevelUnload`, que cambia de escena. Con la pantalla cubierta guarda el progreso, pasa a `StandBy`, descarga el nivel, reanuda el tiempo y libera recursos.

## Nivel, cámara y entrada

`LevelController` entrega a `LevelService` un `LevelRootsDataContext` con las raíces de la escena. `LevelService` crea un `LevelHandlerGrid`, emite `LevelLoadedEvent` y, al descargar, libera el handler y devuelve los objetos al pool. `LevelHandlerBase` es la base para dividir la lógica del nivel; el handler de cuadrícula y `LevelDataAsset` están todavía vacíos.

`CameraController` entrega la cámara de la escena a `CameraService`. `InputsService` recibe los callbacks del Input System, emite eventos de pausa y cancelar, y expone `PointerPosition`. `RaycastService` combina esa posición con la cámara para detectar colliders.

## Escenas y UI

`SceneFlowService` traduce intenciones (ir al menú o al juego) y tipos de transición a llamadas a `SceneService`. Este carga la escena de transición, sustituye la escena actual de forma aditiva y retira la transición.

La UI sigue View + Presenter: la vista recibe la interacción de Unity y el presenter decide qué hacer. `PopupFlowService` abre pausa, ajustes y confirmación de salida sobre `PopupService`, y cierra el popup actual con la acción de cancelar. Los popups devuelven resultados en objetos de datos, como `PopupPauseData.ReturnToMain`. `PopupService` y `PoolService` reutilizan instancias.

## Datos y persistencia

- `SettingsService` aplica audio, VSync y FPS, y los guarda con `Registry`.
- `ProgressionService` hereda de `PersistenceService` y guarda `ProgressionData` en JSON, con estados derivados de `BaseDataState` identificados por texto.
- `CurrencyService` mantiene las monedas en memoria y emite un evento al cambiar. `HudCurrency` lo escucha. Cada moneda se define con un `CurrencyDataEntity`.

## Patrones

| Patrón | Dónde |
|---|---|
| Service Locator | `ServiceLocator` |
| Composition Root | `Boot` |
| State | Fases de gameplay |
| Observer | `EventService` |
| View + Presenter (MVP) | Menú y popups |
| Object Pool | `PoolService`, `PopupService` |
| Configuración por datos | ScriptableObjects |
