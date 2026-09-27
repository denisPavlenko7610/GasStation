# Урок 055. Safety system: что значат ошибки

Проверки работают в редакторе (и development-билдах). Каждая ошибка — это настоящая гонка данных, которая в релизе дала бы мусор или краш.

| Сообщение (суть) | Причина | Решение |
|---|---|---|
| «The previously scheduled job ... writes to ... You must call JobHandle.Complete()» | читаешь/пишешь данные, пока job с ними работает | передай зависимость (`state.Dependency`) или `Complete()` перед доступом |
| «... has been declared as [ReadOnly] in the job, but you are writing to it» | запись в поле `[ReadOnly]` | убери атрибут или не пиши |
| «... is not allowed to be written from a parallel job ... index out of range of range [start..end]» | в `IJobParallelFor` пишешь не в свой индекс | пиши только в `[index]`; для другого — `[NativeDisableParallelForRestriction]` (если уверен, что нет гонок) или ECB |
| «ComponentLookup ... can not be written in parallel» | запись в lookup из ScheduleParallel | пиши через ECB или однопоточной job |
| «The container has been deallocated» | Dispose до завершения job | `.Dispose(jobHandle)` — освобождение после job |
| «A Native Collection has not been disposed» | утечка | `Dispose`, или аллокатор `Temp` / `WorldUpdateAllocator` |
| «EntityManager ... not part of the exclusive transaction» | доступ к миру во время асинхронной загрузки/transaction | не трогать мир из чужих колбэков (пример — баг аналитики Unity Physics при выходе из Play) |

`[NativeDisableParallelForRestriction]`, `[NativeDisableContainerSafetyRestriction]` — выключают проверки. Это «я знаю, что делаю»: ставь только с комментарием, почему гонки нет.
