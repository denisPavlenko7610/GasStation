# Уроки 101–104. Netcode for Entities

> Пакет `com.unity.netcode` 6.6.0 установлен. Рабочий пример — `NetCubeGame.cs` + сцена `L101_104_Netcode.unity`: подключение по RPC, ghost-куб с владельцем, WASD с предсказанием (проверено: клиент ведёт куб чуть впереди сервера).
>
> **Ловушка:** установка Netcode подменяет запуск миров во всём проекте (Server+Client вместо Default World). Это исправляет `LessonsNetcodeBootstrap.cs` — не удаляй его, пока пакет стоит, иначе игра начнёт считаться дважды.

## 101. Ghosts и снапшоты
- Ghost — сущность, которую сервер реплицирует клиентам. Authoring: `GhostAuthoringComponent` на префабе (тип: Interpolated / Predicted / OwnerPredicted).
- Реплицируются только поля с `[GhostField]`:
```csharp
public struct Health : IComponentData { [GhostField] public int Value; }
```
- Сервер шлёт снапшоты с приоритетами и дельта-сжатием; клиент применяет их к своим копиям ghost'ов.
- Спавн — только на сервере (`Instantiate` ghost-префаба); клиенты получат его сами.

## 102. Client prediction
- Свой персонаж клиент симулирует сам в `PredictedSimulationSystemGroup`; при приходе снапшота откатывается к серверному состоянию и пересимулирует тики до текущего.
- Код в predicted-группе должен быть **детерминированным от ввода и тика**: никакого `Time.deltaTime` из UnityEngine, `Random` без seed от тика, чтения несинхронизированных данных.
- `SystemAPI.Time` внутри группы — время тика. Проверка «это первый раз симулируем тик?»: `NetworkTime.IsFirstTimeFullyPredictingTick` (эффекты и звуки только тогда, иначе повторятся при пересимуляции).

## 103. Ввод и RPC
```csharp
public struct PlayerInput : IInputComponentData { public float2 Move; public InputEvent Jump; }
```
- `IInputComponentData` собирается на клиенте, отправляется на сервер, доступен в predicted-системах обеих сторон. `InputEvent` — для «нажатий», чтобы они не терялись между тиками.
- RPC — разовые команды: `struct GoInGame : IRpcCommand { }`, отправка — сущность с `SendRpcCommandRequest`.

## 104. Lag compensation и тестирование
- Lag compensation (Unity Physics + Netcode): сервер «откатывает» коллайдеры на момент выстрела клиента — `PhysicsWorldHistorySingleton`.
- Тестирование в редакторе: **PlayMode Tools** — число тестовых клиентов, искусственный пинг и потери пакетов. Всегда проверяй с пингом 100–200 мс.
- Типичные баги: эффект проигрывается дважды (пересимуляция), рассинхрон из-за недетерминизма, «прыгающие» объекты из-за неправильного типа ghost.
