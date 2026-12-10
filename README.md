# CertBlocker-NoAdmin

Версия [CertBlocker](https://github.com/1565gfd/CertBlocker), для работы которой не требуются права администратора. Программа помечает сертификат как недоверенный только для **текущего пользователя Windows**, добавляя его в хранилище `CurrentUser\\Disallowed`. Повышение прав через UAC и доступ к Параметрам Windows не требуются.

![platform](https://img.shields.io/badge/platform-Windows%207–11-0078D6?logo=windows&logoColor=white)
![framework](https://img.shields.io/badge/.NET%20Framework-4.x-512BD4)
![admin](https://img.shields.io/badge/admin-not%20required-2ECC71)
![license](https://img.shields.io/badge/license-MIT-2ECC71)

> **Версия RU/EN.** Это модификация оригинального [CertBlocker-NoAdmin](https://github.com/1565gfd/CertBlocker-NoAdmin) v1.0.2 (коммит `931fa57`): добавлено переключение языка интерфейса между русским и английским. Работа с сертификатами не менялась.

![Скриншот](docs/screenshot.png)

*Скриншот — из оригинальной версии; в этой сборке справа от кнопок добавлен список выбора языка.*

## Возможности

- Интерфейс на русском и английском с переключением без перезапуска.
- Блокировка сертификата из файла (`.cer`, `.crt`, `.der`, `.pem`).
- Поиск установленных корневых сертификатов и блокировка выбранного сертификата.
- Просмотр ранее заблокированных сертификатов и их разблокировка.
- Экспорт сертификата в файл `.cer`.

## Отличия от основной версии

Блокировка применяется только к текущей учётной записи Windows (`CurrentUser`), а не ко всей системе. Взамен программе не требуются права администратора.

## Инструкция

1. **Запуск.** Скачайте сборку из Releases и откройте `CertBlocker-NoAdmin.exe`. Права администратора не нужны.
2. **Блокировка из файла.** Выберите добавление сертификата, укажите файл `.cer`, `.crt`, `.der` или `.pem`, проверьте его и подтвердите действие.
3. **Поиск установленного сертификата.** Найдите нужную запись в списке корневых сертификатов, проверьте имя и отпечаток (thumbprint), затем выполните блокировку.
4. **Разблокировка и экспорт.** Выберите сертификат в списке заблокированных и выполните разблокировку. Если доступен экспорт, сохраните открытую часть сертификата в `.cer`.
5. **Область действия.** Изменения вносятся в `CurrentUser\Disallowed` и касаются только текущей учётной записи Windows.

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

## Язык интерфейса

- При запуске язык выбирается по языку интерфейса Windows: русский — для русской системы, английский — для остальных.
- Переключить язык можно в любой момент в списке «Русский / English» справа от кнопок в верхней части окна.
- Язык можно задать параметром запуска: `CertBlocker.exe --lang=en` или `CertBlocker.exe --lang=ru` (например, в свойствах ярлыка).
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

## Другие версии

- [CertBlocker](https://github.com/1565gfd/CertBlocker) — системная версия; требуются права администратора.
- [CertBlocker-NoAdmin](https://github.com/1565gfd/CertBlocker-NoAdmin) — версия для текущего пользователя; права администратора не требуются.
- [CertBlocker-Lite](https://github.com/1565gfd/CertBlocker-Lite) — минимальная версия без прав администратора.

## Отказ от ответственности

Программа предоставляется «как есть», без каких-либо явных или подразумеваемых гарантий. Автор не несёт ответственности за действия пользователей при работе с программой, включая её ненадлежащее использование, изменение настроек доверия к сертификатам, перебои в работе служб, проблемы безопасности, потерю данных и любые другие последствия — в максимально допустимой применимым законодательством степени. Пользователь самостоятельно отвечает за понимание принципов работы программы и наличие полномочий на её использование в соответствующих системах. Ничто в этом отказе от ответственности не исключает и не ограничивает ответственность в случаях, когда такое исключение или ограничение запрещено применимым законодательством.

## Лицензия

[MIT](LICENSE)

---

## English version

> **Unofficial English documentation / Неофициальная английская документация.** The English version has not been officially released. / Англоязычная версия ещё не выпущена официально.


# CertBlocker-NoAdmin

A version of [CertBlocker](https://github.com/1565gfd/CertBlocker) that does not require administrator privileges. It marks a certificate as untrusted for the **current Windows user** only by adding it to the `CurrentUser\\Disallowed` store. UAC elevation and access to Windows Settings are not required.

> **RU/EN edition.** This is a modification of the original [CertBlocker-NoAdmin](https://github.com/1565gfd/CertBlocker-NoAdmin) v1.0.2 (commit `931fa57`) that adds switching of the interface language between Russian and English. Certificate handling is unchanged.

## Features

- Russian and English interface, switchable without a restart.
- Block a certificate from a file (`.cer`, `.crt`, `.der`, `.pem`).
- Find installed root certificates and block a selected certificate.
- View and unblock previously blocked certificates.
- Export a certificate to a `.cer` file.

## Differences from the main edition

Blocking applies only to the current Windows account (`CurrentUser`), not to the entire system. Administrator privileges are not required.

## Usage

1. **Launch.** Download the build from Releases and open `CertBlocker-NoAdmin.exe`. Administrator privileges are not required.
2. **Block from a file.** Choose the certificate import/block action, select a `.cer`, `.crt`, `.der`, or `.pem` file, verify it, and confirm.
3. **Find an installed certificate.** Locate it in the root certificate list, check its name and thumbprint, and then block it.
4. **Unblock or export.** Select the intended entry in the blocked list and unblock it. If export is available, save the public certificate data as `.cer`.
5. **Scope.** Changes are made in `CurrentUser\Disallowed` and affect only the current Windows account.

**Safety:** Do not block certificates whose purpose you do not understand. This may affect websites and applications for the current user. Some programs, including Firefox, use a separate certificate store.

**Troubleshooting:** Check the file format, current account, and selected store. Restart the target application to verify the result.

## Requirements

- Windows 7–11.
- .NET Framework 4.x (included with Windows).

## Build

Run the following command in PowerShell from the project root directory:

```powershell
powershell -ExecutionPolicy Bypass -File .\\build.ps1
```

## Interface language

- At startup the language follows the Windows display language: Russian on a Russian system, English otherwise.
- The language can be switched at any time with the "Русский / English" list to the right of the buttons at the top of the window.
- The language can also be set with a launch parameter: `CertBlocker.exe --lang=en` or `CertBlocker.exe --lang=ru` (for example, in a shortcut's properties).
- The choice is not remembered between launches: the application writes no settings to the registry or to files.
- System dialogs (file picker, Yes/No buttons) and Windows error messages appear in the system language.

## Integrity verification

To calculate the file's SHA-256 hash, run:

```powershell
Get-FileHash -Algorithm SHA256 .\\CertBlocker-NoAdmin.exe
```

The hash published in the original repository refers to the official **v1.0.2** release and does not match this modified build.

## Notes

- The application is not signed with a developer certificate. Windows SmartScreen may display a warning on first launch.
- The only system change is an entry in the `CurrentUser\\Disallowed` store. It can be reversed using the "Unblock" button.
- The application does not use network connections or launch external processes.

## Other editions

- [CertBlocker](https://github.com/1565gfd/CertBlocker) — system-wide edition; administrator privileges are required.
- [CertBlocker-NoAdmin](https://github.com/1565gfd/CertBlocker-NoAdmin) — current-user edition; administrator privileges are not required.
- [CertBlocker-Lite](https://github.com/1565gfd/CertBlocker-Lite) — minimal edition without administrator privileges.

## Disclaimer

This software is provided **"as is"**, without warranty of any kind, express or implied. The author is not responsible for actions taken by users with this software, including improper use, changes to certificate trust settings, service interruptions, security issues, data loss, or other consequences, to the maximum extent permitted by applicable law. Users are responsible for ensuring that they understand the software's operation and have the authority to use it on the systems concerned. Nothing in this disclaimer excludes or limits liability where such exclusion or limitation is prohibited by applicable law.

## License

[MIT](LICENSE)
