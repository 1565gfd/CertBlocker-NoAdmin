# CertBlocker-NoAdmin

Версия [CertBlocker](https://github.com/1565gfd/CertBlocker), не требующая прав
администратора. Помечает сертификат недоверенным для **текущего пользователя**,
добавляя его в хранилище `CurrentUser\Disallowed`. UAC не запрашивается, доступ к
Настройкам Windows не нужен.

## English description

CertBlocker-NoAdmin is a version of [CertBlocker](https://github.com/1565gfd/CertBlocker) that does not require administrator privileges. It marks a certificate as untrusted for the **current Windows user** by adding it to the `CurrentUser\\Disallowed` store. It does not request UAC elevation or require access to Windows Settings.


![platform](https://img.shields.io/badge/platform-Windows%207–11-0078D6?logo=windows&logoColor=white)
![framework](https://img.shields.io/badge/.NET%20Framework-4.x-512BD4)
![admin](https://img.shields.io/badge/admin-not%20required-2ECC71)
![license](https://img.shields.io/badge/license-MIT-2ECC71)

![Скриншот](docs/screenshot.png)

## Возможности

- Блокировка сертификата из файла (`.cer`, `.crt`, `.der`, `.pem`).
- Поиск установленных корневых сертификатов и блокировка выбранного.
- Просмотр и разблокировка ранее заблокированных сертификатов.
- Экспорт сертификата в `.cer`.

## Отличие от основной версии

Блокировка применяется только к текущей учётной записи Windows (`CurrentUser`),
а не ко всей системе. Взамен не требуются права администратора.

## Требования

- Windows 7–11.
- .NET Framework 4.x (входит в состав Windows).

## Сборка

```powershell
powershell -ExecutionPolicy Bypass -File .\build.ps1
```

## Проверка целостности

```powershell
Get-FileHash -Algorithm SHA256 .\CertBlocker-NoAdmin.exe
```

SHA-256 релиза **v1.0.2**:

```
D6E2B38E1D57A9C287BEC9C6570202C12DC0F16F1B6B3EA91F434E0E62DAE41A
```

## Примечания

- Приложение не подписано — возможно предупреждение SmartScreen при первом запуске.
- Единственное изменение — запись в хранилище `CurrentUser\Disallowed`, обратимая
  кнопкой «Разблокировать». Сеть не используется, внешние процессы не запускаются.

## Версии

- [CertBlocker](https://github.com/1565gfd/CertBlocker) — для всей системы, требуются права администратора.
- [CertBlocker-NoAdmin](https://github.com/1565gfd/CertBlocker-NoAdmin) — для текущего пользователя, без прав администратора.
- [CertBlocker-Lite](https://github.com/1565gfd/CertBlocker-Lite) — минимальная версия без прав администратора.


## Disclaimer

This software is provided **"as is"**, without warranty of any kind, express or implied. The author is not responsible for actions taken by users with this software, including improper use, changes to certificate trust settings, service interruptions, security issues, data loss, or other consequences, to the maximum extent permitted by applicable law. Users are responsible for ensuring that they understand the software's operation and have the authority to use it on the systems concerned. Nothing in this disclaimer excludes or limits liability where such exclusion or limitation is prohibited by applicable law.

## Лицензия

[MIT](LICENSE)
