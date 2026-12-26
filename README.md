# Тешевле

Реалистичная 3D-игра о деревне Тешевле, Барановичский район, Брестская область, Беларусь.

## Утверждённый стек
- Unity 6.7 LTS — Editor `6000.6.12f1`
- C# и Universal Render Pipeline (URP)
- URP package `17.5.0` — совместимая базовая версия для Unity 6.7
- Гибридный подход: GIS задаёт планировку и положение объектов, уникальные 3D-модели вручную реконструируют дома и окружение
- Главный приоритет: географический и визуальный реализм

## Что уже лежит в репозитории
- `ProjectSettings/ProjectVersion.txt` и `Packages/manifest.json` — начальная конфигурация Unity.
- `Assets/_Project/Scripts/Runtime/World/Coordinates/` — метрическая система координат и локальное начало мира.
- `Assets/_Project/Scripts/Runtime/World/Roads/` — первый прототип построения 3D-полотна дорог из подготовленного JSON.
- `Assets/_Project/Data/GIS/Processed/roads.demo.json` — синтетическая тестовая линия, не геометрия Тешевле.
- `docs/` — архитектура, GIS-процесс, дорожная карта и стандарт визуального качества.

## Первый запуск
1. Установить Unity Hub и Unity Editor `6000.6.12f1`.
2. В Unity Hub выбрать **Add > Add project from disk** и указать корень клонированного репозитория.
3. Дождаться установки пакетов из `Packages/manifest.json`.
4. Создать URP Pipeline Asset через **Assets > Create > Rendering > URP Asset (with Universal Renderer)**, сохранить в `Assets/_Project/Settings/` и назначить в Project Settings > Graphics и настройках качества.
5. Создать пустой GameObject, добавить `RoadNetworkImporter` (Unity автоматически добавит обязательный `WorldOrigin`) и назначить `Assets/_Project/Data/GIS/Processed/roads.demo.json` как JSON TextAsset. Оставить включённым параметр **Build On Start**.
6. Нажать Play: при запуске сцены импортёр построит одну временную тестовую дорогу. Это только smoke test генератора, а не участок настоящей деревни.
7. После проверки выйти из Play Mode и сохранить Unity `.meta`-файлы и созданные настройки в Git.

## Документация
- [Визуальный стандарт: реалистичная графика уровня GTA V](docs/ART_DIRECTION.md)
- [Технологический стек](docs/TECH_STACK.md)
- [Архитектура](docs/ARCHITECTURE.md)
- [Дорожная карта](docs/ROADMAP.md)
- [Подготовка GIS-данных](docs/GIS_DATA_PIPELINE.md)

## Источники и лицензии
Для OpenStreetMap необходимо указывать **© OpenStreetMap contributors** и соблюдать ODbL. Контур здания на карте не подтверждает внешний вид фасада — его нужно проверять отдельно. Условия DEM, спутниковых снимков, фотографий и сторонних ассетов проверяются отдельно.

## Статус
Это технический bootstrap и первый прототип импортера дорог. Синтетическая линия включена только для smoke test. Полная 3D-карта Тешевле, реальные геоданные, модели зданий и готовая игровая сцена ещё не добавлены. Код ещё нужно открыть и проверить в Unity Editor 6000.6.12f1.
