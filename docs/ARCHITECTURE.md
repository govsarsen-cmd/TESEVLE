# Архитектура проекта

Принцип: модульная архитектура, разделение Editor-инструментов и runtime-систем, данные отдельно от поведения.

## Предлагаемая структура Unity Assets

- Assets/_Project/Art/Materials
- Assets/_Project/Art/Textures
- Assets/_Project/Art/Models
- Assets/_Project/Art/Animations
- Assets/_Project/Audio
- Assets/_Project/Data/GIS
- Assets/_Project/Data/Buildings
- Assets/_Project/Data/World
- Assets/_Project/Prefabs/Buildings
- Assets/_Project/Prefabs/Environment
- Assets/_Project/Prefabs/Props
- Assets/_Project/Prefabs/Vehicles
- Assets/_Project/Scenes/Bootstrap
- Assets/_Project/Scenes/World
- Assets/_Project/Scenes/Interiors
- Assets/_Project/Scripts/Runtime/Core
- Assets/_Project/Scripts/Runtime/World
- Assets/_Project/Scripts/Runtime/Streaming
- Assets/_Project/Scripts/Runtime/Player
- Assets/_Project/Scripts/Runtime/Vehicles
- Assets/_Project/Scripts/Runtime/Interaction
- Assets/_Project/Scripts/Runtime/Audio
- Assets/_Project/Scripts/Runtime/UI
- Assets/_Project/Scripts/Editor/GIS
- Assets/_Project/Scripts/Editor/Importers
- Assets/_Project/Scripts/Editor/Validation
- Assets/_Project/Settings

## Границы модулей

- Core: конфигурация проекта, сцено-загрузка, общие интерфейсы и диагностика.
- GIS Editor: импорт, проверка и конвертация GIS-источников; не выполняется в игровой сборке.
- World Runtime: чтение подготовленных данных и регистрация игровых объектов.
- Roads: геометрия дорожного полотна, обочин и разметки.
- Buildings: выбор префаба по типу и идентификатору, привязка к участку, уровни детализации.
- Terrain: поверхность, высоты, растительность и природные объекты.
- Streaming: аддитивная загрузка и выгрузка секторов мира.
- Player / Vehicles: независимые системы управления персонажем и транспортом.
- Interaction: взаимодействия с дверьми, предметами и объектами окружения.
- UI / Audio: интерфейс и звуковая среда, не связанные напрямую с GIS-импортом.

## Сцены

- Bootstrap — точка входа и инициализация сервисов.
- World_* — отдельные сектора внешнего мира.
- Interior_* — интерьеры, загружаемые отдельно или аддитивно.
- Сцены не должны дублировать глобальные менеджеры. Владение сервисами определяется в одном месте.

## Поток подготовки карты

1. OSM / DEM / подтверждённые источники.
2. QGIS / GDAL: очистка и метрическая перепроекция.
3. Подготовленные GeoJSON и метаданные.
4. Unity Editor GIS Import Pipeline.
5. ScriptableObject, Mesh и Prefab data.
6. Секторные сцены внешнего мира.
7. Runtime streaming.

## Правила кода

- C# с nullable-контекстом там, где он поддерживается конфигурацией проекта.
- Явные типы для публичных API, сериализуемых данных и межмодульных контрактов.
- Маленькие компоненты с одной ответственностью; не создавать монолитные менеджеры.
- События и интерфейсы для слабосвязной коммуникации между системами.
- Избегать поиска объектов по имени и глобальных статических синглтонов без необходимости.
- Для сложной логики использовать конечные автоматы и явные состояния.
- Вводить EditMode и PlayMode тесты для GIS-преобразований, масштаба, загрузки секторов и критической игровой логики.

## Контроль качества

До принятия изменений проверять:
1. Открывается ли проект в зафиксированной версии Unity.
2. Есть ли ошибки компиляции C# и импорта ассетов.
3. Сохраняются ли .meta-файлы.
4. Совпадает ли метрический масштаб и ориентация геоданных.
5. Нет ли случайного коммита Library, Temp, Obj или локальных настроек IDE.
