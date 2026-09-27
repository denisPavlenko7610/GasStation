# Урок 052. state.Dependency — как системы связывают jobs

- У каждой системы есть `state.Dependency` (JobHandle). Перед `OnUpdate` Unity кладёт туда handle всех jobs других систем, которые **пишут то, что ты читаешь**, или **читают то, что ты пишешь**.
- `new Job().ScheduleParallel()` без аргументов внутри системы делает: `state.Dependency = job.ScheduleParallel(state.Dependency)` — код генерируется автоматически.
- Вручную (IJobFor/IJobChunk): `state.Dependency = job.Schedule(..., state.Dependency);` — **обязательно** присваивай результат обратно, иначе следующая система не будет ждать твою job → ошибка safety или гонка данных.
- Две независимые jobs одной системы можно запустить параллельно и объединить: `state.Dependency = JobHandle.CombineDependencies(a, b);`.
- `state.Dependency.Complete()` — дождаться всего сейчас (sync point). Нужно редко: для чтения результата на главном потоке в этом же кадре.
- Зависимости строятся по компонентам, которые система объявила (через Query, lookups, handles). Данные вне ECS (свои NativeArray в синглтоне) система не отслеживает — такие зависимости протягивай сам.
