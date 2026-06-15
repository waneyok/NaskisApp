# Наскис — Информационная система страховой компании

## Описание

**Наскис** — десктопное приложение для управления страховой компанией. Позволяет вести учёт клиентов, полисов, страховых случаев и платежей с разграничением прав доступа.

## Возможности

- **Управление клиентами** — добавление, удаление, поиск по фамилии, имени, телефону, ИНН
- **Управление полисами** — привязка к клиентам, отслеживание сроков и статусов
- **Учёт страховых случаев** — фиксация событий, сумм ущерба, статусов
- **Управление платежами** — привязка к страховым случаям
- **Разграничение прав доступа** — три роли: Администратор, Менеджер, Оператор

## Роли пользователей

| Роль | Доступ |
|------|--------|
| **Администратор** | Полный доступ ко всем разделам, включая управление пользователями и ролями |
| **Менеджер** | Доступ ко всем разделам, кроме управления пользователями и ролями |
| **Оператор** | Только просрочивание клиентов и полисов (без добавления/удаления) |

## Технологии

- **Платформа:** WPF (.NET Framework 4.7.2)
- **Язык:** C#
- **База данных:** MSSQL (Entity Framework 5, Database-First)
- **Архитектура:** Многостраничное приложение с TabControl

## Структура проекта

```
NaskisApp/
├── Models/           # Модели данных (EF) и контекст БД
│   ├── AppData.cs    # Статический доступ к контексту
│   ├── Clients.cs    # Клиенты
│   ├── Policies.cs   # Полисы
│   ├── InsuranceCases.cs  # Страховые случаи
│   ├── Payments.cs   # Платежи
│   ├── Users.cs      # Пользователи
│   └── Roles.cs      # Роли
├── Pages/            # Страницы интерфейса
│   ├── ClientsPage.xaml
│   ├── PoliciesPage.xaml
│   ├── InsuranceCasesPage.xaml
│   ├── PaymentsPage.xaml
│   ├── UsersPage.xaml
│   ├── RolesPage.xaml
│   └── AboutPage.xaml
├── Dialogs/          # Диалоги добавления записей
│   ├── AddClientDialog.xaml
│   ├── AddPolicyDialog.xaml
│   ├── AddInsuranceCaseDialog.xaml
│   ├── AddPaymentDialog.xaml
│   ├── AddUserDialog.xaml
│   └── AddRoleDialog.xaml
├── LoginWindow.xaml  # Окно авторизации
├── MainWindow.xaml   # Главное окно с TabControl
├── App.xaml          # Ресурсы и стили
└── Converters.cs     # Конвертеры для привязки данных
```

## Установка и запуск

1. Клонировать репозиторий
2. Открыть `NaskisApp.slnx` в Visual Studio
3. Убедиться, что установлены NuGet-пакеты (EntityFramework 5.0)
4. Настроить строку подключения к БД в `App.config`
5. Собрать и запустить (F5)

## Подключение к базе данных

Строка подключения находится в `App.config`:

```xml
<connectionStrings>
    <add name="InsuranceCompanyEntities"
         connectionString="metadata=res://*/Models.Model1.csdl|res://*/Models.Model1.ssdl|res://*/Models.Model1.msl;provider=System.Data.SqlClient;provider connection string=&quot;data source=HOME-PC\SQLEXPRESS;initial catalog=InsuranceCompany;integrated security=True;MultipleActiveResultSets=True;App=EntityFramework&quot;"
         providerName="System.Data.EntityClient" />
</connectionStrings>
```

Измените `data source` и `initial catalog` в соответствии с вашим сервером MSSQL.

## Скриншоты

Приложение использует корпоративную цветовую схему:

- **Основной брендовый:** Глубокий синий `#123B6D`
- **Акцентный:** Бирюзовый `#1FA8A3`
- **Успех/защита:** Изумрудный `#2E8B57`
- **Фон:** Светло-серый `#F4F7FA`
- **Текст:** Графитовый `#2D3748`
- **Дополнительный акцент:** Золотистый `#D9A441`

## Автор

**waneyok** — [github.com/waneyok](https://github.com/waneyok)

## Лицензия

© 2026 Наскис. Все права защищены.
