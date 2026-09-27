# Урок 094. Тестирование

**1. Чистая логика (главное, 90% тестов).** Формулы в static-классах тестируются обычным NUnit в EditMode — как `Assets/Tests/EditMode` этой игры (195 тестов, 5 секунд):
```csharp
[Test]
public void FirstDayPatience_OnlyTheFirstDayIsLenient()
{
    Assert.Greater(StationMath.FirstDayPatience(1), 1f);
    Assert.AreEqual(1f, StationMath.FirstDayPatience(2));
}
```

**2. Системы в тестовом мире.** Когда важна связка компонентов и порядок:
```csharp
[Test]
public void Stun_WearsOff()
{
    using var world = new World("Test");
    var em = world.EntityManager;
    var system = world.CreateSystem<StunSystem>();           // только нужные системы

    var e = em.CreateEntity();
    em.AddComponentData(e, new Stunned { TimeLeft = 0.5f });
    em.AddComponentData(e, new Speed());

    world.SetTime(new Unity.Core.TimeData(1.0, 1.0f));        // dt = 1 c
    system.Update(world.Unmanaged);
    world.EntityManager.CompleteAllTrackedJobs();            // дождаться jobs системы

    Assert.IsFalse(em.IsComponentEnabled<Stunned>(e));
}
```
- В тестовом мире нет автоматических систем: добавляй только тестируемые (и ECB-системы, если нужны).
- Тестовую сборку (asmdef) подключай к `Unity.Entities` и к своей рантайм-сборке; `testables` в manifest не нужен для своих сборок.
- Бейкинг и подсцены тестировать дорого — оставь это ручным проверкам и PlayMode-тестам на критичных сценах.
