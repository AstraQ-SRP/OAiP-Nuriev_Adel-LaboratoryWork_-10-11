# VoidAurora

Студенческий WPF-проект ювелирного магазина на **C# + XAML + EF Core**.

## Что реализовано
- авторизация пользователя и администратора;
- регистрация;
- восстановление пароля по email через SMTP;
- хеширование паролей через Argon2;
- главное окно с фильтрами и сортировкой;
- каталог из 18 товаров из seed-данных;
- отдельное окно карточки товара;
- избранное;
- корзина;
- оформление заказа;
- кнопка **«Оплатить»** отключена по условию;
- админ-панель для CRUD товаров и управления ролями пользователей;
- Code First + Fluent API + миграции.

## Тестовый администратор
- **Email:** admin@voidaurora.local
- **Пароль:** Admin123!

## Настройка почты
В `App.config` нужно заполнить:
- `SmtpEmail`
- `SmtpPassword`

Для Mail.ru используйте пароль для внешних приложений.

## Подключение к БД
По умолчанию используется:

```xml
Server=(localdb)\mssqllocaldb;Database=VoidAuroraDB;Trusted_Connection=True;TrustServerCertificate=True;
```

При запуске приложение вызывает миграции автоматически через `Database.Migrate()`.

## Если нужно пересоздать миграции вручную
```powershell
Add-Migration InitialCreate
Update-Database
```
# OAiP-Nuriev_Adel-LaboratoryWork_-10-11
