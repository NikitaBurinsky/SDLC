# Описание дизайна программного обеспечения (Software Design Description, SDD)

## Для программного комплекса «NutriTrack» (Трекер-калькулятор питания)

**Версия:** 1.2  
**Статус:** Согласовано  
**Автор:** Буринский Н. А. (студент гр. 450504)  
**Организация:** БГУИР, Факультет компьютерных систем и сетей, Кафедра ЭВМ  
**Дата изменения:** 19.11.2026  

---

## Оглавление

<!-- TOC -->
* [1. Введение](#1-введение)
  * [1.1 Назначение документа](#11-назначение-документа)
  * [1.2 Область применения](#12-область-применения)
  * [1.3 Определения, акронимы и сокращения](#13-определения-акронимы-и-сокращения)
  * [1.4 Ссылки](#14-ссылки)
  * [1.5 Обзор документа](#15-обзор-документа)
* [2. Обзор архитектурного дизайна](#2-обзор-архитектурного-дизайна)
  * [2.1 Задачи и интересы стейкхолдеров](#21-задачи-и-интересы-стейкхолдеров)
  * [2.2 Выбранные архитектурные точки зрения (Viewpoints)](#22-выбранные-архитектурные-точки-зрения-viewpoints)
* [3. Системные требования и ранжирование приоритетов](#3-системные-требования-и-ранжирование-приоритетов)
  * [3.1 Шкала приоритетов (System Priority Scale 10–50)](#31-шкала-приоритетов-system-priority-scale-1050)
  * [3.2 Спецификация функциональных системных требований](#32-спецификация-функциональных-системных-требований)
  * [3.3 Спецификация нефункциональных требований и атрибутов качества](#33-спецификация-нефункциональных-требований-и-атрибутов-качества)
* [4. Проектные архитектурные представления (Design Views)](#4-проектные-архитектурные-представления-design-views)
  * [4.1 Контекстное и контейнерное представление (Context & Container C4)](#41-контекстное-и-контейнерное-представление-context--container-c4)
  * [4.2 Логическое представление: Модульная Чистая Архитектура (Clean Architecture)](#42-логическое-представление-модульная-чистая-архитектура-clean-architecture)
  * [4.3 Информационное представление: Реляционная схема базы данных (ERD)](#43-информационное-представление-реляционная-схема-базы-данных-erd)
  * [4.4 Представление взаимодействия: Процесс поиска и кэширования продуктов](#44-представление-взаимодействия-процесс-поиска-и-кэширования-продуктов)
  * [4.5 Алгоритмическое представление: Математический расчет уварки/ужарки блюд](#45-алгоритмическое-представление-математический-расчет-уваркиужарки-блюд)
  * [4.6 Физическое представление и архитектура развёртывания (Deployment View)](#46-физическое-представление-и-архитектура-развёртывания-deployment-view)
  * [4.7 Динамические поведенческие модели UML 2.5 (Dynamic Behavior Models)](#47-динамические-поведенческие-модели-uml-25-dynamic-behavior-models)
    * [4.7.1 Модель вариантов использования (Use Case Model)](#471-модель-вариантов-использования-use-case-model)
    * [4.7.2 Диаграмма активности процесса расчета рецепта (Activity Diagram)](#472-диаграмма-активности-процесса-расчета-рецепта-activity-diagram)
    * [4.7.3 Диаграмма состояний кулинарного рецепта (State Machine Diagram)](#473-диаграмма-состояний-кулинарного-рецепта-state-machine-diagram)
    * [4.7.4 Диаграмма последовательности расчета и логирования (Sequence Diagram)](#474-диаграмма-последовательности-расчета-и-логирования-sequence-diagram)
* [4.8 Статическое моделирование архитектуры на языке UML 2.5 (Static Structure Models)](#48-статическое-моделирование-архитектуры-на-языке-uml-25-static-structure-models)
    * [4.8.1 Диаграмма классов предметной области и чистой архитектуры (Class Diagram)](#481-диаграмма-классов-предметной-области-и-чистой-архитектуры-class-diagram)
    * [4.8.2 Диаграмма компонентов и интерфейсных контрактов (Component Diagram)](#482-диаграмма-компонентов-и-интерфейсных-контрактов-component-diagram)
    * [4.8.3 Диаграмма развёртывания и физической топологии (Deployment Diagram)](#483-диаграмма-развёртывания-и-физической-топологии-deployment-diagram)
* [5. Сводка архитектурных решений (ADR)](#5-сводка-архитектурных-решений-adr)
* [6. Приложения](#6-приложения)
<!-- TOC -->

---

## История изменений

| Версия | Дата | Причина изменений | Автор |
| :--- | :--- | :--- | :--- |
| 0.1 | 12.11.2026 | Формирование первичного каркаса SDD на основе согласованного SRS v1.0 | Буринский Н. А. |
| 0.2 | 15.11.2026 | Добавление архитектурных представлений C4, Clean Architecture и ER-диаграммы | Буринский Н. А. |
| 1.0 | 19.11.2026 | Включение спецификации системных требований с приоритетами 10–50, модуля QuestPDF-отчетов и финализация проектных представлений | Буринский Н. А. |
| 1.1 | 30.11.2026 | Добавление динамических поведенческих моделей UML 2.5 (Use Case, Activity, State Machine, Sequence) и ADR-0005 | Буринский Н. А. |
| 1.2 | 30.11.2026 | Добавление статических моделей UML 2.5 (диаграммы классов, компонентов, развёртывания) и ADR-0006 | Буринский Н. А. |

---

## 1. Введение

### 1.1 Назначение документа
Настоящий документ «Описание дизайна программного обеспечения» (Software Design Description, SDD) представляет собой комплексную архитектурную спецификацию программного веб-комплекса «NutriTrack». Документ разработан в соответствии со стандартами IEEE 1016-2009 и ISO/IEC/IEEE 42010.

Назначение документа — трансляция бизнес- и пользовательских требований, утвержденных в Спецификации требований к ПО (SRS v1.0), в конкретные технические, архитектурные, компонентные и информационные решения. Документ служит единым нормативно-техническим руководством (Single Source of Truth) для:
- системных архитекторов и ведущих разработчиков при проектировании интерфейсов и сервисов;
- разработчиков бэкенда (C# / .NET 8) и фронтенда (TypeScript / React) при реализации модулей;
- инженеров по обеспечению качества (QA) при создании тест-планов интеграционного и компонентного тестирования;
- DevOps-инженеров при настройке инфраструктуры контейнеризации и CI/CD;
- Заказчика для контроля соблюдения архитектурных рамок и проектных соглашений.

### 1.2 Область применения
Проектируемая система «NutriTrack» — кроссплатформенный распределенный программный комплекс для персонализированного учета питания, автоматического вычисления суточного метаболического расхода энергии (BMR/TDEE) и ведения пищевого журнала. 

Ключевой функциональной особенностью («изюминкой») системы является математический калькулятор сложных составных блюд с учетом физико-химических коэффициентов термической обработки (уварки круп, овощей и ужарки мяса/рыбы), позволяющий вычислять достоверную энергетическую ценность на 100 г готового блюда. В системе также реализуется модуль двухуровневого кэширования для работы с внешней базой Open Food Facts и подсистема аналитического экспорта еженедельных отчетов в форматах PDF/Excel.

### 1.3 Определения, акронимы и сокращения

| Термин / Акроним | Определение |
| :--- | :--- |
| **SDD** | Software Design Description — описание архитектурного проекта программного средства. |
| **SRS** | Software Requirements Specification — спецификация требований к ПО. |
| **ADR** | Architectural Decision Record — протокол фиксации ключевого архитектурного решения. |
| **Clean Architecture** | Архитектурный шаблон разделения ПО на концентрические слабосвязанные слои (Domain, Application, Infrastructure, Presentation). |
| **BMR** | Basal Metabolic Rate — уровень базового обмена веществ. |
| **TDEE** | Total Daily Energy Expenditure — суточный расход энергии с учетом фактора физической активности. |
| **КБЖУ** | Калории, Белки, Жиры, Углеводы. |
| **Open Food Facts (OFF)** | Международная открытая база данных пищевых продуктов с REST API. |
| **QuestPDF** | Современная open-source библиотека генерации документов PDF для .NET на основе движка 2D-графики SkiaSharp. |
| **SPA** | Single Page Application — веб-приложение, выполняющее динамическую отрисовку на стороне клиента. |
| **JWT** | JSON Web Token — компактный защищенный формат передачи утверждений для аутентификации. |

### 1.4 Ссылки
1. **SRS NutriTrack v1.0** — Спецификация требований к ПО «NutriTrack», Буринский Н. А., 2026.
2. **IEEE Std 1016-2009** — IEEE Standard for Information Technology — Systems Design — Software Design Descriptions.
3. **ISO/IEC/IEEE 42010:2011** — Systems and software engineering — Architecture description.
4. **СТП 01-2017** — Стандарт предприятия. Общие требования к оформлению студенческих работ. Мн.: БГУИР, 2017.
5. **Open Food Facts API Reference (v2)** — https://openfoodfacts.github.io/api-documentation/.

### 1.5 Обзор документа
Раздел 2 регламентирует задачи стейкхолдеров и структуру архитектурных представлений. Раздел 3 содержит формализованный реестр системных требований с кодификацией приоритетов 10–50. В Разделе 4 представлены детальные модели (диаграммы C4, схема Clean Architecture, реляционная модель данных ERD, Sequence-диаграмма кэширования, алгоритм термообработки и контейнерное развертывание). Раздел 5 приводит перечень протоколов архитектурных решений (ADR).

---

## 2. Обзор архитектурного дизайна

### 2.1 Задачи и интересы стейкхолдеров

| Стейкхолдер | Ключевые интересы и задачи (Concerns) | Отражение в архитектуре |
| :--- | :--- | :--- |
| **Заказчик (Product Owner)** | Соблюдение сроков выпуска MVP, контроль совокупной стоимости владения (TCO), уникальность функционала (калькулятор уварки). | Модульная архитектура, приоритизация бэклога 10–50, оптимизация затрат путем разделения ролей (Senior + Junior). |
| **Конечный пользователь** | Скорость отклика UI (< 200 мс), доступность базы продуктов без задержек, простота ввода сложных рецептов, читаемые отчеты. | Клиентский кэш, реактивный SPA (React + Tailwind), двухуровневое серверное кэширование, экспорт отчетов через QuestPDF. |
| **Команда разработки** | Четкое разграничение ответственности, тестируемость бизнес-правил без внешних зависимостей, удобство масштабирования. | Применение Clean Architecture (Core Domain изолирован от БД и Web API), DTO, строгая типизация в TypeScript и C#. |
| **DevOps / Администраторы** | Воспроизводимость развертывания, низкое потребление памяти, надежность хранения данных, изоляция контейнеров. | Docker-compose спецификация, реляционная СУБД PostgreSQL с индексами, healthcheck endpoints. |

### 2.2 Выбранные архитектурные точки зрения (Viewpoints)

В соответствии с IEEE 1016-2009 выбраны следующие ключевые точки зрения:
1. **Контекстное и компонентное представление** — макроархитектура, границы системы и протоколы взаимодействия.
2. **Логическое представление** — внутренняя слоистая организация классов и модулей по принципам Clean Architecture.
3. **Информационное представление** — реляционная модель персистентных данных, целостность и связи сущностей.
4. **Представление взаимодействия** — динамика сетевых запросов и алгоритм гибридного кэширования.
5. **Алгоритмическое представление** — математический аппарат расчета нутриентов термообработанных блюд.
6. **Представление развертывания** — узлы исполнения, сетевые порты и контейнеризация.

---

## 3. Системные требования и ранжирование приоритетов

### 3.1 Шкала приоритетов (System Priority Scale 10–50)

Для однозначного планирования инкрементов разработки и балансировки ресурсов принята следующая шкала приоритетов (ранжирование от наивысшего к минимальному):

| Ранг приоритета | Англоязычное обозначение | Семантическое значение и влияние на релиз |
| :---: | :--- | :--- |
| **10** | **Highest (Critical Core)** | Абсолютный блокер MVP. Без реализации данного функционала система не имеет практической ценности и не может быть запущена. |
| **20** | **High (Essential Feature)** | Ключевой дифференцирующий функционал и атрибуты критического качества (Killer Feature, безопасность, базовые SLA). |
| **30** | **Medium (Value-Add Feature)** | Значимые сервисные функции и интеграции, существенно улучшающие UX и операционную надежность системы. |
| **40** | **Low (Supporting / Nice to Have)** | Вспомогательные возможности (трекинг сопутствующих параметров, второстепенные визуализации), реализуемые при наличии резерва времени. |
| **50** | **Lowest (Deferred)** | Факультативные функции, планируемые к рассмотрению на пост-релизных этапах (версии 1.1+). |

### 3.2 Спецификация функциональных системных требований

| Идентификатор | Модуль системы | Описание системного требования | Ссылка на SRS | Priority |
| :--- | :--- | :--- | :--- | :---: |
| **SYS-REQ-001** | Nutrition Engine | Автоматический расчет показателей BMR и TDEE на основе формулы Миффлина — Сан Жеора с динамической калькуляцией целевого баланса КБЖУ в зависимости от выбранного дефицита/профицита. | REQ-FUNC-001 | **10** (Highest) |
| **SYS-REQ-002** | Diary Management | Ведение суточного журнала приемов пищи (Завтрак, Обед, Ужин, Перекус), добавление порций, автоматическое суммирование КБЖУ дня с визуализацией прогресс-баров. | REQ-FUNC-002 | **10** (Highest) |
| **SYS-REQ-003** | Recipe Thermal Engine | Моделирование кулинарных рецептов: учет исходных сырых ингредиентов, фактической массы готового блюда и автоматический пересчет удельного КБЖУ на 100 г готовой продукции («изюминка»). | REQ-FUNC-003 | **20** (High) |
| **SYS-REQ-004** | OFF Integration & Cache | Поиск продуктов в каталоге Open Food Facts API по штрихкоду/названию с локальной персистентной репликацией в СУБД PostgreSQL и L1 in-memory кэшированием. | REQ-FUNC-004 | **30** (Medium) |
| **SYS-REQ-005** | Hydration Tracker | Учет потребления воды с шагом 250 мл, автоматический расчет суточной гидратационной нормы (30 мл/кг) и визуализация статуса гидробаланса. | REQ-FUNC-005 | **40** (Low) |
| **SYS-REQ-006** | Reporting & Export | Генерация структурированных еженедельных аналитических отчетов по динамике нутриентов и веса с экспортом в векторный PDF (QuestPDF) и Excel (OpenXML). *(Согласовано во 2-м раунде)* | — | **30** (Medium) |

### 3.3 Спецификация нефункциональных требований и атрибутов качества

| Идентификатор | Категория | Описание нефункционального требования | Метрика / Критерий приемки | Priority |
| :--- | :--- | :--- | :--- | :---: |
| **SYS-NFR-SEC** | Безопасность | Хранение учетных данных пользователей: хеширование паролей алгоритмом BCrypt (cost factor >= 11), передача данных исключительно по TLS 1.3/HTTPS, авторизация REST API через Stateless JWT. | Отсутствие открытых паролей в БД, валидация сигнатуры токенов при каждом API-запросе. | **10** (Highest) |
| **SYS-NFR-PERF** | Производительность | Время формирования ответа бэкенда на типовые запросы чтения журнала и поиска в локальном кэше продуктов не должно превышать 200 мс при 50 одновременных пользователях. | 95-й перцентиль времени отклика API < 200 мс под нагрузкой. | **20** (High) |
| **SYS-NFR-REL** | Надежность | Сохранение непрерывности работы пользовательского интерфейса при недоступности или тайм-аутах внешнего API Open Food Facts. | Изоляция сбоев (Circuit Breaker / Fallback на локальный кэш), отсутствие сбоев 500 в клиенте. | **30** (Medium) |
| **SYS-NFR-PORT** | Переносимость | Полная контейнеризация всех компонентов сервиса с использованием Docker и декларативного оркестратора Docker Compose. | Развертывание готового контура командой `docker compose up -d` на любой ОС с Docker Engine. | **30** (Medium) |

---

## 4. Проектные архитектурные представления (Design Views)

### 4.1 Контекстное и контейнерное представление (Context & Container C4)

Система NutriTrack представляет собой трехуровневую распределенную веб-систему, интегрированную с внешним облачным сервисом Open Food Facts.

```mermaid
C4Context
    title C4 Context & Container Diagram — Программный комплекс NutriTrack

    Person(user, "Пользователь", "Ведет учет рациона, рассчитывает рецепты и отслеживает КБЖУ")

    System_Boundary(c1, "Контур NutriTrack") {
        Container(spa, "NutriTrack Web SPA", "React 18, TypeScript, Tailwind CSS", "Предоставляет интерактивный пользовательский интерфейс, локальное состояние и визуализацию")
        Container(api, "NutriTrack Backend API", "ASP.NET Core 8 Web API, C#", "Обрабатывает бизнес-логику, вычисляет BMR/TDEE, управляет рецептами и генерирует отчеты")
        ContainerDb(db, "База данных", "PostgreSQL 16", "Хранит профили пользователей, журнал приемов пищи, сохраненные рецепты и кэш продуктов")
    }

    System_Ext(off, "Open Food Facts API", "Внешняя открытая база продуктов (JSON REST API)")

    Rel(user, spa, "Взаимодействует через браузер", "HTTPS")
    Rel(spa, api, "Выполняет REST API вызовы", "JSON / HTTPS / JWT")
    Rel(api, db, "Чтение и запись персистентных данных", "TCP / IP (EF Core / Npgsql)")
    Rel(api, off, "Поиск продуктов по штрихкоду и названию", "HTTPS REST API")
```

### 4.2 Логическое представление: Модульная Чистая Архитектура (Clean Architecture)

Внутренняя структура бэкенд-сервиса базируется на принципах Clean Architecture (Инверсия зависимостей). Ядро системы не зависит от фреймворков и библиотек доступа к данным.

```mermaid
graph TD
    subgraph Presentation ["Слой представления (API & UI)"]
        Controllers["API Контроллеры (AuthController, DiaryController, RecipeController, ReportController)"]
        Middlewares["Middleware (ExceptionHandling, JwtAuthMiddleware)"]
    end

    subgraph Infrastructure ["Слой инфраструктуры (External Services & Persistence)"]
        EFCore["EF Core DbContext & Migrations"]
        PostgresRepo["Репозитории PostgreSQL (UserRepository, ProductCacheRepo, DiaryRepo)"]
        OffClient["Внешний HTTP-клиент OpenFoodFactsClient"]
        PdfGenerator["Генератор отчетов QuestPdfReportService"]
    end

    subgraph Application ["Слой прикладной логики (Use Cases & Commands)"]
        Services["Сервисы приложений (DiaryService, RecipeCalculationService, AuthService)"]
        DTOs["Data Transfer Objects (DTO) & Валидаторы FluentValidation"]
        Interfaces["Интерфейсы репозиториев и внешних адаптеров"]
    end

    subgraph Domain ["Слой доменной модели (Core Domain)"]
        Entities["Доменные сущности (User, MealEntry, Recipe, FoodItem, WaterLog)"]
        ValueObjects["Объекты-значения (Macronutrients, CookingLossFactor)"]
        DomainLogic["Доменные калькуляторы (MifflinStJeorFormula, ThermalLossCalculator)"]
    end

    Controllers --> Services
    Services --> Interfaces
    Services --> DomainLogic
    Services --> Entities
    PostgresRepo -.->|реализует| Interfaces
    OffClient -.->|реализует| Interfaces
    PdfGenerator -.->|реализует| Interfaces
    EFCore --> PostgresRepo
```

### 4.3 Информационное представление: Реляционная схема базы данных (ERD)

Хранение данных организовано в реляционной СУБД PostgreSQL. Схема нормализована до 3-й нормальной формы (3NF), обеспечивая ссылочную целостность и изоляцию пользовательских данных.

```mermaid
erDiagram
    USERS ||--o{ MEAL_ENTRIES : "содержит"
    USERS ||--o{ RECIPES : "создает"
    USERS ||--o{ WATER_LOGS : "фиксирует"
    RECIPES ||--|{ RECIPE_INGREDIENTS : "включает"
    FOOD_ITEMS ||--o{ RECIPE_INGREDIENTS : "используется как"
    FOOD_ITEMS ||--o{ MEAL_ENTRIES : "указывает на"

    USERS {
        uuid id PK
        varchar email UK
        varchar password_hash
        varchar full_name
        varchar gender
        int age
        float height_cm
        float current_weight_kg
        float target_weight_kg
        varchar activity_level
        varchar goal
        float target_calories
        timestamp created_at
    }

    FOOD_ITEMS {
        uuid id PK
        varchar barcode UK
        varchar name
        varchar brand
        float calories_per_100g
        float proteins_per_100g
        float fats_per_100g
        float carbs_per_100g
        boolean is_cached_from_off
        timestamp updated_at
    }

    MEAL_ENTRIES {
        uuid id PK
        uuid user_id FK
        uuid food_item_id FK
        date consumed_date
        varchar meal_type
        float portion_grams
        float calculated_calories
        timestamp created_at
    }

    RECIPES {
        uuid id PK
        uuid user_id FK
        varchar title
        text description
        float raw_total_weight_grams
        float cooked_total_weight_grams
        float yield_percentage
        float calories_per_100g_cooked
        float proteins_per_100g_cooked
        float fats_per_100g_cooked
        float carbs_per_100g_cooked
        timestamp created_at
    }

    RECIPE_INGREDIENTS {
        uuid id PK
        uuid recipe_id FK
        uuid food_item_id FK
        float raw_weight_grams
    }

    WATER_LOGS {
        uuid id PK
        uuid user_id FK
        date log_date
        int glasses_count
        int total_volume_ml
        timestamp updated_at
    }
```

### 4.4 Представление взаимодействия: Процесс поиска и кэширования продуктов

Для минимизации сетевых задержек и исключения превышения лимитов внешнего API (Open Food Facts Rate Limits) реализована многоуровневая архитектура кэширования:

```mermaid
sequenceDiagram
    autonumber
    actor User as Клиент (React SPA)
    participant API as ASP.NET Core API
    participant Cache as L1 In-Memory Cache
    participant DB as L2 PostgreSQL (FoodItems)
    participant OFF as L3 Open Food Facts API

    User->>API: GET /api/products/search?query=молоко
    API->>Cache: Проверка наличия ключа query в RAM
    alt Кэш L1 содержит результат (Cache Hit)
        Cache-->>API: Возврат списка продуктов
        API-->>User: HTTP 200 OK (быстрый ответ < 10 мс)
    else Промах в L1 (Cache Miss)
        API->>DB: Поиск в таблице FoodItems (ilike %query%)
        alt Найдены записи в БД L2 (DB Hit)
            DB-->>API: Возврат сохраненных продуктов
            API->>Cache: Сохранение выборки в L1 (TTL = 30 мин)
            API-->>User: HTTP 200 OK (ответ < 50 мс)
        else Записи в локальной БД отсутствуют (Full Miss)
            API->>OFF: HTTPS GET /cgi/search.pl?search_terms=молоко&json=1
            alt Успешный ответ от внешнего сервиса
                OFF-->>API: Массив данных продуктов в JSON
                API->>DB: Сохранение продуктов в FoodItems (is_cached=true)
                API->>Cache: Запись в память L1
                API-->>User: HTTP 200 OK (ответ ~ 250-400 мс)
            else Сбой / Таймаут внешнего сервиса Open Food Facts
                OFF-->>API: Ошибка 504 Gateway Timeout / Network Error
                API-->>User: Возврат локальных совпадений + Warning флаг (Graceful Fallback)
            end
        end
    end
```

### 4.5 Алгоритмическое представление: Математический расчет уварки/ужарки блюд

Ядром функциональной «изюминки» системы является математический алгоритм, инвариантный к направлению термической усадки продукта.

#### Математическая модель
Пусть сложный кулинарный рецепт $R$ состоит из множества сырых ингредиентов $\{I_1, I_2, \dots, I_n\}$. Каждый ингредиент $I_k$ характеризуется весом в сыром виде $m_k$ (г) и содержанием нутриентов на 100 г: $c_k$ (ккал), $p_k$ (белки, г), $f_k$ (жиры, г), $u_k$ (углеводы, г).

1. Суммарная масса сырых ингредиентов:
$$M_{raw} = \sum_{k=1}^{n} m_k$$

2. Суммарная абсолютная калорийность и масса макронутриентов сырого набора:
$$E_{total} = \sum_{k=1}^{n} \left( \frac{m_k \cdot c_k}{100} \right)$$
$$P_{total} = \sum_{k=1}^{n} \left( \frac{m_k \cdot p_k}{100} \right), \quad F_{total} = \sum_{k=1}^{n} \left( \frac{m_k \cdot f_k}{100} \right), \quad U_{total} = \sum_{k=1}^{n} \left( \frac{m_k \cdot u_k}{100} \right)$$

3. Фактическая масса готового блюда $M_{cooked}$ фиксируется пользователем после завершения термической обработки (взвешивание готового продукта за вычетом массы посуды).

4. Коэффициент термической деформации (усадки/разваривания) $\Delta$:
$$\Delta = \frac{M_{cooked} - M_{raw}}{M_{raw}} \times 100\%$$
- При $\Delta < 0$ имеет место **ужарка/выкипание** (например, мясной фарш теряет до 25% влаги, энергетическая плотность на 100 г растет).
- При $\Delta > 0$ имеет место **разваривание** (например, крупы впитывают воду, энергетическая плотность на 100 г падает).

5. Итоговая удельная энергетическая ценность на 100 г готового блюда:
$$C_{100g} = \frac{E_{total}}{M_{cooked}} \times 100$$
$$P_{100g} = \frac{P_{total}}{M_{cooked}} \times 100, \quad F_{100g} = \frac{F_{total}}{M_{cooked}} \times 100, \quad U_{100g} = \frac{U_{total}}{M_{cooked}} \times 100$$

Данная формула абсолютно сохраняет закон сохранения энергии (суммарные нутриенты блюда равны сумме исходных компонентов за вычетом испарившейся воды, не несущей калорий).

### 4.6 Физическое представление и архитектура развёртывания (Deployment View)

Развертывание системы полностью контейнеризовано в рамках единой виртуальной сети `nutritrack-network`.

```mermaid
graph TB
    subgraph Host ["Физический или виртуальный сервер (Linux / Windows Docker Host)"]
        subgraph Ports ["Сетевые порты хоста"]
            P80["Порт :80 / :443 (HTTP/HTTPS)"]
            P5432["Порт :5432 (Localhost dev access)"]
        end

        subgraph Compose ["Docker Compose Environment"]
            Nginx["Контейнер: nutritrack-frontend<br/>Образ: nginx:alpine<br/>React SPA статические файлы"]
            Backend["Контейнер: nutritrack-backend<br/>Образ: mcr.microsoft.com/dotnet/aspnet:8.0<br/>ASP.NET Core Web API (Kestrel :5000)"]
            Postgres["Контейнер: nutritrack-db<br/>Образ: postgres:16-alpine<br/>СУБД PostgreSQL :5432"]
            
            subgraph Volumes ["Persistent Storage (Docker Volumes)"]
                PgData[("pgdata_volume<br/>Данные таблиц PostgreSQL")]
                LogData[("logs_volume<br/>Логи работы бэкенда")]
            end
        end
    end

    P80 --> Nginx
    Nginx -->|Reverse Proxy /api/*| Backend
    Backend -->|Npgsql TCP| Postgres
    Postgres --> PgData
    Backend --> LogData
    P5432 -.->|только для администрирования| Postgres
```

---

### 4.7 Динамические поведенческие модели UML 2.5 (Dynamic Behavior Models)

Для детальной спецификации динамического поведения программного комплекса «NutriTrack» на этапе выполнения (Runtime) разработана система поведенческих моделей UML 2.5, развивающая концептуальные требования SRS и логические слои Clean Architecture.

#### 4.7.1 Модель вариантов использования (Use Case Model)

Модель вариантов использования формализует внешние функциональные границы комплекса, категории взаимодействующих субъектов и сценарии использования.

**Перечень действующих лиц (Актёров):**
1. **Пользователь (User)** — физическое лицо, ведущее индивидуальный пищевой дневник, производящее калькуляцию суточного рациона и кулинарных рецептов.
2. **Диетолог / Администратор (Nutritionist / Admin)** — привилегированный пользователь, управляющий нормативными базами нутриентов и составляющий верифицированные шаблоны рационов.
3. **Сервис Open Food Facts (OFF API)** — внешняя открытая информационная система, поставляющая данные о штрихкодах и составе фабричных продуктов.

```mermaid
flowchart LR
    User["Пользователь"]
    Admin["Администратор / Диетолог"]
    OFF["Внешний сервис Open Food Facts"]

    subgraph SystemBoundary ["Границы комплекса NutriTrack"]
        UC_Auth(["Авторизоваться в системе"])
        UC_Profile(["Рассчитать суточные нормы BMR/TDEE"])
        UC_Diary(["Вести суточный дневник питания"])
        UC_Recipe(["Рассчитать составной рецепт с термообработкой"])
        UC_Search(["Найти продукт в каталоге / кэше"])
        UC_Water(["Вести учет гидробаланса"])
        UC_Report(["Экспортировать аналитический отчет"])
        UC_Validate(["Валидировать весовые коэффициенты"])
        UC_FetchOFF(["Запросить продукт из внешнего REST API"])
        UC_ManageCatalog(["Модерировать нормативную базу продуктов"])
    end

    User --> UC_Auth
    User --> UC_Profile
    User --> UC_Diary
    User --> UC_Recipe
    User --> UC_Search
    User --> UC_Water
    User --> UC_Report

    Admin --> UC_ManageCatalog
    Admin --|> User

    UC_Diary -.->|"<<include>>"| UC_Auth
    UC_Recipe -.->|"<<include>>"| UC_Validate
    UC_Recipe -.->|"<<include>>"| UC_Auth
    UC_Profile -.->|"<<include>>"| UC_Auth

    UC_Search -.->|"<<extend>> [Cache Miss]"| UC_FetchOFF
    UC_FetchOFF --> OFF
    UC_Report -.->|"<<extend>> [Выбор формата PDF/Excel]"| UC_Diary
```

#### 4.7.2 Диаграмма активности процесса расчета рецепта (Activity Diagram)

Диаграмма активности визуализирует алгоритм создания сложного составного кулинарного рецепта с учетом физико-химических потерь массы (уварки/ужарки), расчета удельного КБЖУ на 100 г готового блюда и сохранения порции в суточный рацион.

```mermaid
flowchart TD
    Start([Начало: Запрос на создание блюда]) --> InputIngredients[Добавление сырых ингредиентов и массы]
    InputIngredients --> CalcRawSum[Вычисление суммарной массы сырых продуктов M_raw и исходного КБЖУ]
    CalcRawSum --> CookDecision{Проводится ли термообработка?}
    
    CookDecision -- Нет (сырое блюдо) --> SetYieldRaw[M_yield = M_raw, k_loss = 1.0]
    CookDecision -- Да --> CookingProcess[Термическая обработка: варка / жарка / запекание]
    
    CookingProcess --> WeighCooked[Взвешивание готового блюда: ввод M_yield]
    WeighCooked --> ValidateYield{M_yield > 0 и M_yield <= 1.5 * M_raw?}
    
    ValidateYield -- Ошибка (некорректный вес) --> ShowWeightError[Отображение предупреждения валидации]
    ShowWeightError --> WeighCooked
    
    ValidateYield -- Корректно --> CalcLossFactor[Расчет коэффициента уварки k_loss = M_yield / M_raw]
    SetYieldRaw --> Calc100g[Расчет удельной пищевой ценности на 100 г готового блюда]
    CalcLossFactor --> Calc100g
    
    Calc100g --> DisplayCard[Формирование карточки блюда и отображение удельного КБЖУ]
    DisplayCard --> LogDecision{Добавить порцию в дневник питания?}
    
    LogDecision -- Нет --> SaveRecipeOnly[Сохранение рецепта в персональную кулинарную книгу]
    LogDecision -- Да --> SelectMeal[Выбор категории приема пищи: Завтрак / Обед / Ужин / Перекус]
    
    SelectMeal --> InputPortionWeight[Ввод массы съеденной порции M_portion]
    InputPortionWeight --> RecalcPortion[Пропорциональный расчет КБЖУ порции = KBJU_100g * M_portion / 100]
    RecalcPortion --> CommitToDiary[Атомарная запись порции в дневник питания PostgreSQL]
    
    SaveRecipeOnly --> EndNode([Конец процесса])
    CommitToDiary --> UpdateDailyTotals[Мгновенный пересчет прогресс-баров дневного рациона]
    UpdateDailyTotals --> EndNode
```

#### 4.7.3 Диаграмма состояний кулинарного рецепта (State Machine Diagram)

Диаграмма состояний отражает жизненный цикл составного кулинарного рецепта (`Recipe`) как ключевой сущности предметной области, правила смены состояний, события и сторожевые условия (guards).

```mermaid
stateDiagram-v2
    [*] --> Draft : Создание нового рецепта (NewRecipe)
    
    state Draft {
        [*] --> Empty : Инициализация структуры
        Empty --> AddingIngredients : AddIngredient() [ингредиент валиден]
        AddingIngredients --> AddingIngredients : AddIngredient() / RemoveIngredient()
    }
    
    Draft --> IngredientsAssembled : CommitIngredients() [кол-во ингредиентов >= 2, M_raw > 0]
    Draft --> Discarded : Cancel() [отмена пользователем]
    
    IngredientsAssembled --> CookingInProgress : StartCooking() [термообработка выбрана]
    IngredientsAssembled --> NutrientsCalculated : SkipCooking() [сырой салат / микс, M_yield = M_raw]
    
    state CookingInProgress {
        [*] --> ThermalAction : Варка / Жарка / Запекание
        ThermalAction --> AwaitingWeight : Окончание кулинарного процесса
    }
    
    CookingInProgress --> NutrientsCalculated : InputYieldWeight(M_yield) [M_yield > 0 && M_yield <= 1.5 * M_raw]
    
    state NutrientsCalculated {
        [*] --> ReadyToLog : Карточка КБЖУ на 100 г сформирована
        ReadyToLog --> ReadyToLog : UpdatePortion()
    }
    
    NutrientsCalculated --> LoggedToDiary : SaveAndLog(meal_id, portion_grams) [portion > 0]
    NutrientsCalculated --> SavedToBook : SaveToBookOnly()
    
    LoggedToDiary --> Archived : ArchiveRecipe() [удаление или завершение сезона]
    SavedToBook --> Archived : ArchiveRecipe()
    Discarded --> [*]
    Archived --> [*]
```

#### 4.7.4 Диаграмма последовательности расчета и логирования (Sequence Diagram)

Диаграмма последовательности иллюстрирует хронологию синхронных вызовов, валидацию DTO и транзакционную запись между слоями Clean Architecture при калькуляции блюда и внесении в суточный рацион.

```mermaid
sequenceDiagram
    autonumber
    actor User as Пользователь
    participant View as RecipeModal (React SPA)
    participant API as RecipeController (ASP.NET Core)
    participant Engine as ThermalEngine (Application)
    participant Repo as DiaryRepository (Infrastructure)
    participant DB as PostgreSQL 16 (Database)

    User ->> View: Нажимает "Рассчитать и добавить в дневник"
    View ->> API: POST /api/v1/recipes/calculate-and-log (RecipeCreateDto)
    activate API
    
    API ->> API: Валидация JWT и структуры DTO (FluentValidation)
    alt Ошибка валидации DTO (M_yield <= 0)
        API -->> View: 400 Bad Request ("Некорректная масса готового блюда")
        View -->> User: Отображение ошибки в модальном окне
    else DTO валиден
        API ->> Engine: CalculateYieldNutrition(ingredients, rawWeight, yieldWeight)
        activate Engine
        Engine ->> Engine: Вычисление k_loss = yieldWeight / rawWeight
        Engine ->> Engine: Расчет удельного КБЖУ на 100 г готового продукта
        Engine ->> Engine: Расчет абсолютного КБЖУ съеденной порции
        Engine -->> API: RecipeCalculatedResultDto
        pop Engine

        API ->> Repo: SaveRecipeAndLogEntryAsync(recipeDto, mealType, portionGrams)
        activate Repo
        Repo ->> DB: BEGIN TRANSACTION
        Repo ->> DB: INSERT INTO recipes (title, yield_weight, k_loss, kbju_100g)
        Repo ->> DB: INSERT INTO recipe_ingredients (recipe_id, product_id, raw_weight)
        Repo ->> DB: INSERT INTO diary_entries (user_id, meal_type, recipe_id, portion_weight, consumed_kbju)
        Repo ->> DB: COMMIT
        DB -->> Repo: Success (Transaction Committed)
        Repo -->> API: DiaryEntryCreatedDto
        pop Repo

        API -->> View: 201 Created (DiaryEntryCreatedDto + RecipeSummary)
        View -->> User: Обновление дневной сводки КБЖУ и закрытие модального окна
    end
    pop API
```

---


### 4.8 Статическое моделирование архитектуры на языке UML 2.5 (Static Structure Models)

В развитие концептуальных диаграмм C4 и динамических моделей UML 2.5 выполнена детальная спецификация статической объектной, компонентной и физической структуры системы «NutriTrack».

#### 4.8.1 Диаграмма классов предметной области и чистой архитектуры (Class Diagram)

Диаграмма классов (`images/fig_6_1_class.png`) специфицирует классы подсистемы расчёта сложных кулинарных рецептов и их распределение по слоям Clean Architecture:
1. **Слой Domain (Ядро предметной области):**
   - Абстрактный базовый класс `BaseEntity`: инкапсулирует общие поля идентификации и аудита (`Id`, `CreatedAt`, `UpdatedAt`) с использованием отношения обобщения (`<|--`) для доменных сущностей;
   - Агрегат `Recipe` (Aggregate Root): управляет жизненным циклом рецепта (`RecipeState`), расчётом суммарных нутриентов, вычисляемого коэффициента выхода (`/YieldFactor`) и нутриентов на 100 г готового блюда. Включает строгую композицию (`*--`) со списком ингредиентов `RecipeIngredient` и агрегацию (`o--`) с профилем термообработки `ThermalLossProfile`;
   - Сущность `RecipeIngredient`: хранит ссылку на продукт `FoodItem`, массу сырого продукта `RawWeightGrams`, расчётную массу после кулинарной обработки и объект удержанных нутриентов `RetainedNutrients`;
   - Сущность `FoodItem`: базовый продукт из каталога со стандартным профилем пищевой ценности на 100 г;
   - Объекты-значения (Value Objects): неизменяемые структуры `NutritionValues` (калории, белки, жиры, углеводы, вода) и `ThermalLossProfile` (способ приготовления `CookingMethod`, температура, длительность, коэффициенты испарения влаги и вытапливания жира);
   - Интерфейс доменного сервиса `IThermalLossCalculator` и его реализация `ThermalLossCalculator` (отношение реализации `<|..`): инкапсулируют алгоритмы расчёта потерь и коэффициента выхода. Агрегат `Recipe` взаимодействует с калькулятором через зависимость использования (`..>` `<<use>>`).
2. **Слой Application (Службы приложения):**
   - Команды и DTO: `CreateRecipeCommand`, `RecipeDto`;
   - Обработчик команды `CreateRecipeCommandHandler`: оркестрирует выполнение сценария, загружает продукты через `IFoodItemRepository`, создаёт агрегат `Recipe` (`<<create>>`), вызывает калькулятор и сохраняет изменения через абстрактный интерфейс `IRecipeRepository`.
3. **Слой Infrastructure (Инфраструктура и хранилище данных):**
   - Класс `PostgreSqlRecipeRepository`: реализует интерфейс `IRecipeRepository` с использованием контекста базы данных `NutriTrackDbContext`, скрывая детали SQL и реляционного отображения.
4. **Слой Presentation (Контроллеры Web API):**
   - Контроллер `RecipesController`: обрабатывает внешние HTTP-запросы, передавая команды через диспетчер `IMediator`.

![Диаграмма классов подсистемы расчёта рецептов](../images/fig_6_1_class.png)

#### 4.8.2 Диаграмма компонентов и интерфейсных контрактов (Component Diagram)

Диаграмма компонентов (`images/fig_6_2_component.png`) определяет модульное разбиение системы и интерфейсы взаимодействия по принципу инверсии зависимостей:
1. **Клиентский уровень (React SPA):**
   - Компоненты интерфейса: `RecipeBuilder` (конструктор рецепта с выбором ингредиентов и способа термообработки), `NutrientVisualizer` (визуализация профиля КБЖУ), `DiaryManager` (журнал приёмов пищи);
   - Клиентский шлюз `ApiClientService`: потребляет внешний интерфейс сервера `IRestRecipesApi (HTTPS / JSON :443)`.
2. **Серверный уровень (`NutriTrack Backend (.NET 9 Web API)`):**
   - Слой `Presentation Layer`: входной порт `HTTPS :443`, `AuthMiddleware` (проверка JWT) и `RecipesController`;
   - Слой `Application Core`: `RecipeCommandHandlers` и `FluentValidationPipeline`. Предоставляет интерфейс `IRecipeService`;
   - Слой `Domain Core`: `RecipeAggregate` и `ThermalLossCalculator`. Предоставляет интерфейс `IThermalCalc`;
   - Слой `Infrastructure Layer`: `PostgreSqlAdapter` (предоставляет `IRecipeRepo`), `OpenFoodFactsAdapter` (предоставляет `IOffClient`), `QuestPdfGenerator` (предоставляет `IPdfExport`).
3. **Внешние подсистемы:**
   - Реляционная СУБД `PostgreSQL 16 (nutritrack_db)`: предоставляет сокет `Npgsql TCP :5432`;
   - Облачный сервис `OpenFoodFacts API`: предоставляет внешний интерфейс `OFF REST v2 :443`.

![Диаграмма компонентов системы NutriTrack](../images/fig_6_2_component.png)

#### 4.8.3 Диаграмма развёртывания и физической топологии (Deployment Diagram)

Диаграмма развёртывания (`images/fig_6_3_deployment.png`) задаёт физические и контейнерные узлы исполнения:
1. **Узел клиента (`Клиентское устройство <<device>>`):**
   - Среда исполнения: `Веб-браузер <<execution environment>>` (Chrome / Safari / Firefox), исполняющий артефакт `nutritrack-spa.bundle` (`index.html`, `app.bundle.js`, `styles.css`).
2. **Серверный узел (`Сервер приложений (Docker Host)`):**
   - Вычислительный узел: `Ubuntu Linux 22.04 LTS x64 (4 vCPU, 8 GB RAM)`;
   - Среда контейнеризации: `Docker Engine 26.x <<execution environment>>`;
   - Контейнеры:
     - `Nginx Reverse Proxy <<container>>`: принимает внешние подключения по портам `80 -> 443`, выполняет TLS-терминацию (`HTTPS / TLS 1.3`), раздаёт статические файлы SPA (`dist/`) с конфигурацией `nginx.conf` и проксирует запросы к API;
     - `NutriTrack Web API <<container>>`: среда `.NET Runtime (Kestrel)`, исполняющая скомпилированные сборки `NutriTrack.Api.dll`, `NutriTrack.Domain.dll`, `NutriTrack.Application.dll`, `NutriTrack.Infrastructure.dll` и конфигурацию `appsettings.Production.json` на внутреннем порту `:5000` в мостовой сети `nutritrack-net`;
     - `PostgreSQL 16.2 <<container>>`: изолированный контейнер СУБД (внутренний порт `:5432`), содержащий схему `nutritrack_db`.
   - Постоянное хранилище: хостовое устройство `Хостовое хранилище (Volume)` (`/var/lib/docker/volumes/pgdata`), монтируемое в контейнер СУБД для сохранения файлов `pg_wal` и `base/` на файловой системе `ext4`.
3. **Внешнее облако OpenFoodFacts (`<<cloud platform>>`):**
   - Среда `OpenFoodFacts Web Cluster`, предоставляющая внешний REST API (`world.openfoodfacts.org API v2`) по протоколу `HTTPS / TLS 1.3` (порт `:443`).

![Диаграмма развёртывания системы NutriTrack](../images/fig_6_3_deployment.png)

---

## 5. Сводка архитектурных решений (ADR)

Архитектурные развилки и технологические выборы зафиксированы в форме отдельных стандартизированных протоколов в каталоге `adr/`:

1. **[ADR-0001: Выбор архитектурного стиля модульного монолита и Clean Architecture](../adr/adr-0001-architecture-style.md)** — обоснование выбора модульного монолита вместо микросервисов для этапа MVP с четким разделением слоев по Clean Architecture.
2. **[ADR-0002: Стратегия двухуровневого кэширования данных Open Food Facts](../adr/adr-0002-openfoodfacts-caching.md)** — реализация L1 MemoryCache + L2 PostgreSQL для снижения сетевых задержек и обеспечения отказоустойчивости при сбоях внешнего API.
3. **[ADR-0003: Модель расчета нутриентов при термической обработке рецептов](../adr/adr-0003-thermal-recipe-calculation.md)** — выбор формулы пересчета КБЖУ готового блюда через отношение исходных суммарных нутриентов к взвешенной чистой массе после термообработки.
4. **[ADR-0004: Выбор серверного движка QuestPDF для генерации отчетов](../adr/adr-0004-pdf-export-questpdf.md)** — утверждение библиотеки QuestPDF (C# / SkiaSharp) для серверной векторной генерации аналитических отчетов вместо клиентских JS-библиотек или браузерных движков.
5. **[ADR-0005: Моделирование динамического поведения системы средствами UML 2.5](../adr/adr-0005-dynamic-behavior-modeling.md)** — выбор нотаций Use Case, диаграммы активности, диаграммы состояний и диаграммы последовательности для спецификации динамических сценариев и жизненных циклов сущностей.
6. **[ADR-0006: Моделирование статической структуры системы средствами UML 2.5](../adr/adr-0006-static-structure-modeling.md)** — разработка диаграмм классов, компонентов и развёртывания для фиксации объектной структуры Clean Architecture, модульных контрактов и контейнерной топологии.

---

## 6. Приложения

### Приложение А. Матрица трассируемости требований (Traceability Matrix)

| Бизнес-требование (SRS) | Системное требование (SDD) | Компонент реализации | Архитектурный протокол |
| :--- | :--- | :--- | :--- |
| REQ-FUNC-001 (BMR/TDEE) | SYS-REQ-001 (Priority 10) | `NutriTrack.Domain.Calculators` | ADR-0001 |
| REQ-FUNC-002 (Дневник питания) | SYS-REQ-002 (Priority 10) | `NutriTrack.Application.DiaryService` | ADR-0001 |
| REQ-FUNC-003 (Уварка/ужарка) | SYS-REQ-003 (Priority 20) | `NutriTrack.Domain.ThermalLoss` | ADR-0003 |
| REQ-FUNC-004 (OFF API) | SYS-REQ-004 (Priority 30) | `NutriTrack.Infrastructure.OffClient` | ADR-0002 |
| REQ-FUNC-005 (Гидробаланс) | SYS-REQ-005 (Priority 40) | `NutriTrack.Application.WaterService` | ADR-0001 |
| — (Экспорт отчетов) | SYS-REQ-006 (Priority 30) | `NutriTrack.Infrastructure.QuestPdf` | ADR-0004 |
| REQ-PERF-001 (Отклик < 200мс) | SYS-NFR-PERF (Priority 20) | Двухуровневый кэш L1/L2 | ADR-0002 |
| REQ-SEC-001 (Безопасность) | SYS-NFR-SEC (Priority 10) | `JwtMiddleware`, BCrypt | ADR-0001 |
