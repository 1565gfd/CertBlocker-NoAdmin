# CertBlocker-NoAdmin

> **Подробное руководство:** [Открыть пошаговую инструкцию по блокировке и разблокировке сертификатов](docs/USER_GUIDE_RU.md).

Версия [CertBlocker](https://github.com/1565gfd/CertBlocker), для работы которой не требуются права администратора. Программа помечает сертификат как недоверенный только для **текущего пользователя Windows**, добавляя его в хранилище `CurrentUser\\Disallowed`. Повышение прав через UAC и доступ к Параметрам Windows не требуются.

![platform](https://img.shields.io/badge/platform-Windows%207–11-0078D6?logo=windows&logoColor=white)
![framework](https://img.shields.io/badge/.NET%20Framework-4.x-512BD4)
![admin](https://img.shields.io/badge/admin-not%20required-2ECC71)
![license](https://img.shields.io/badge/license-MIT-2ECC71)

![Скриншот](docs/screenshot.png)

## Возможности

- Блокировка сертификата из файла (`.cer`, `.crt`, `.der`, `.pem`).
- Поиск установленных корневых сертификатов и блокировка выбранного сертификата.
- Просмотр ранее заблокированных сертификатов и их разблокировка.
- Экспорт сертификата в файл `.cer`.

## Отличия от основной версии

Блокировка применяется только к текущей учётной записи Windows (`CurrentUser`), а не ко всей системе. Взамен программе не требуются права администратора.


## Инструкция

Интерфейс приложения в настоящее время отображается на русском языке. Выполните следующие действия, ориентируясь на указанные ниже названия разделов и кнопок.

1. **Запуск.** Скачайте сборку из Releases и откройте `CertBlocker-NoAdmin.exe`. Права администратора не требуются.
2. **Поиск заблокированных сертификатов.** В нижней части окна найдите раздел `Заблокированные сертификаты (Untrusted / Disallowed):`.
3. **Выбор сертификата.** Нажмите на нужный сертификат в нижней таблице. Перед продолжением проверьте его имя и отпечаток (thumbprint).
4. **Разблокировка.** Нажмите кнопку `Разблокировать выбранный (вернуть доверие)` в левом нижнем углу окна. Если появится диалоговое окно с запросом подтверждения, подтвердите действие.
5. **Область действия.** Сертификат удаляется из `CurrentUser\Disallowed`; изменение применяется только к текущей учётной записи Windows.

**Важно:** не блокируйте сертификаты, назначение которых неизвестно. Это может повлиять на сайты и приложения текущего пользователя. Некоторые программы, включая Firefox, используют отдельное хранилище сертификатов.

**Если что-то не работает:** проверьте формат файла, выбранную учётную запись и хранилище. Перезапустите приложение, в котором проверяете результат.

## Требования

- Windows 7–11.
- .NET Framework 4.x (входит в состав Windows).

## Сборка

Выполните команду в PowerShell из корневой папки проекта:

```powershell
powershell -ExecutionPolicy Bypass -File .\\build.ps1
```

- Выбор не сохраняется между запусками: программа не записывает настройки ни в реестр, ни в файлы.
- Системные диалоги (выбор файла, кнопки «Да/Нет») и тексты ошибок Windows отображаются на языке системы.

## Проверка целостности

Чтобы вычислить SHA-256 хеш файла, выполните:

```powershell
Get-FileHash -Algorithm SHA256 .\\CertBlocker-NoAdmin.exe
```

Хеш, опубликованный в оригинальном репозитории, относится к официальному релизу **v1.0.2** и с этой модифицированной сборкой не совпадает.

## Примечания

- Приложение не подписано сертификатом разработчика. При первом запуске Windows SmartScreen может показать предупреждение.
- Единственное изменение — запись в хранилище `CurrentUser\\Disallowed`. Его можно отменить кнопкой «Разблокировать».
- Приложение не использует сеть и не запускает внешние процессы.

## Другие редакции

- [CertBlocker](https://github.com/1565gfd/CertBlocker) — системная редакция; для изменения системного хранилища нужны права администратора.
- [CertBlocker-Lite](https://github.com/1565gfd/CertBlocker-Lite) — упрощённая редакция для текущего пользователя без поиска установленных сертификатов.

## Отказ от ответственности

Программа предоставляется «как есть», без каких-либо явных или подразумеваемых гарантий. Автор не несёт ответственности за действия пользователей при работе с программой, включая её ненадлежащее использование, изменение настроек доверия к сертификатам, перебои в работе служб, проблемы безопасности, потерю данных и любые другие последствия — в максимально допустимой применимым законодательством степени. Пользователь самостоятельно отвечает за понимание принципов работы программы и наличие полномочий на её использование в соответствующих системах. Ничто в этом отказе от ответственности не исключает и не ограничивает ответственность в случаях, когда такое исключение или ограничение запрещено применимым законодательством.

## Лицензия

[MIT](LICENSE)

---

## English translation

A version of [CertBlocker](https://github.com/1565gfd/CertBlocker) that does not require administrator privileges. It marks a certificate as untrusted only for the **current Windows user** by adding it to the `CurrentUser\\Disallowed` store. UAC elevation and access to Windows Settings are not required.

## Features

- Block certificates from files (`.cer`, `.crt`, `.der`, `.pem`).
- Find installed root certificates and block a selected certificate.
- View and unblock previously blocked certificates.
- Export certificates as `.cer` files.

## How it differs from the main edition

Blocking applies only to the current Windows account (`CurrentUser`), not to the entire computer. In return, the application does not require administrator privileges.

## Instructions

The application interface is currently displayed in Russian. Follow these steps using the Russian button and section names shown below.

1. **Launch.** Download the package from Releases and open `CertBlocker-NoAdmin.exe`. Administrator privileges are not required.
2. **Block from a file.** Click `Заблокировать из файла (.cer/.crt/.pem)…`, select a certificate file (`.cer`, `.crt`, `.der`, or `.pem`), and wait for the status message.
3. **Find installed certificates.** Enter a search term in `Поиск установленных:` and click `Искать`. Verify the name and thumbprint of the result.
4. **Unblock a certificate.** Select the certificate in the lower table, verify its name and thumbprint, and click `Разблокировать выбранный (вернуть доверие)`. Check the selected entry carefully if a confirmation dialog appears.
5. **Scope.** Blocking adds the certificate to `CurrentUser\\Disallowed`; unblocking removes it from that store. The change applies only to the current Windows user.
## Safety and troubleshooting

Do not block certificates whose purpose you do not understand. Incorrect changes can affect websites and applications used by the current Windows user. Some applications, including Firefox, use their own certificate stores. If a file cannot be opened, verify its format and integrity; if an application does not reflect the change, restart it and check which certificate store it uses.

## Requirements

- Windows 7–11.
- .NET Framework 4.x (included with Windows).

## Build

Run this command in PowerShell from the project root:

```powershell
powershell -ExecutionPolicy Bypass -File .\\build.ps1
```

## Integrity check

To calculate the file's SHA-256 hash, run:

```powershell
Get-FileHash -Algorithm SHA256 .\\CertBlocker-NoAdmin.exe
```

The hash published in the original repository belongs to the official **v1.0.2** release and does not match this modified build.

## Notes

- The application is not signed with a developer certificate. Windows SmartScreen may display a warning on first launch.
- The only system change is an entry in the `CurrentUser\\Disallowed` store. It can be reverted with the **Unblock** button.
- The application does not use network connections or launch external processes.

## Other editions

- [CertBlocker](https://github.com/1565gfd/CertBlocker) — system-wide edition; administrator privileges are required to modify the system store.
- [CertBlocker-Lite](https://github.com/1565gfd/CertBlocker-Lite) — simplified current-user edition without installed-certificate search.

## Disclaimer

This software is provided "as is", without express or implied warranties. To the maximum extent permitted by applicable law, the author is not responsible for improper use, changes to certificate trust settings, service interruptions, security issues, data loss, or other consequences resulting from use of the software. Users are responsible for understanding how the software works and ensuring they have the authority to use it on the relevant systems. Nothing in this disclaimer excludes or limits liability where such exclusion or limitation is prohibited by applicable law.

## License

[MIT](LICENSE)
