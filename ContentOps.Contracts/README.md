# ContentOps.Contracts Project (System Specification)

## Description
Центральный инфраструктурный проект («ГОСТ» системы), фиксирующий единые правила взаимодействия между полностью изолированными бизнес-сервисами. Проект не содержит логики и не зависит от других модулей решения, исключая циклические зависимости.

## API & Infrastructure Components
* `IEventBus` — интерфейс единой шины обмена сообщениями в оперативной памяти (`InMemoryEventBus`).
* `IIntegrationEvent` — базовый маркерный интерфейс для всех типов транзакционных событий.

## Integration Events (Общие бланки сообщений)
1. `ContentImportedEvent` — генерируется при успешном завершении парсинга данных. Содержит поля: `Guid ContentId`, `string Title`, `string Content`.
2. `ContentApprovedEvent` — генерируется при успешном прохождении модерации. Содержит поля: `Guid ContentId`, `string Title`.

## High-Performance Diagnostic Utilities
* `LoggerExtensions` — статический компонент сквозного цветного логирования (`this.LogInfo`, `this.LogSuccess`, `this.LogWarning`).
* **Zero-Allocation Magic:** Использование системного атрибута `[CallerFilePath]` позволяет компилятору автоматически определять имя вызывающего сервиса на этапе сборки, полностью исключая тяжелую рефлексию и паттерн-матчинг в рантайме.
