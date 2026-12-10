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

## Подробная инструкция по использованию

### 1. Подготовка и запуск
1. Скачайте файл из раздела Releases этого репозитория и при наличии опубликованного SHA-256 сравните хеш именно с выбранным релизом.
2. Запускайте только сборки из источника, которому доверяете.
3. Откройте `CertBlocker-NoAdmin.exe` обычным способом. Повышение прав через UAC не требуется.

### 2. Выбор языка
Переключите язык в списке «Русский / English» в верхней части окна. Также доступны параметры запуска `--lang=ru` и `--lang=en`. Выбор не сохраняется между запусками.

### 3. Блокировка сертификата из файла
1. Подготовьте сертификат в формате `.cer`, `.crt`, `.der` или `.pem`.
2. Выберите в программе действие добавления/блокировки сертификата из файла.
3. Укажите файл и проверьте сведения о сертификате, если они отображаются.
4. Убедитесь, что выбран правильный сертификат, затем подтвердите операцию.
5. Запись будет добавлена в `CurrentUser\Disallowed` — хранилище недоверенных сертификатов только текущего пользователя Windows.

### 4. Поиск установленного сертификата
1. Откройте список установленных корневых сертификатов.
2. Найдите нужную запись и проверьте имя, издателя и доступные сведения.
3. По возможности сверьте отпечаток сертификата (thumbprint) с надёжным источником.
4. Выберите запись и выполните блокировку.

### 5. Просмотр и разблокировка
1. Откройте список заблокированных сертификатов.
2. Проверьте сведения и отпечаток нужной записи.
3. Выберите сертификат и выполните разблокировку.
4. Убедитесь, что запись исчезла из списка заблокированных.

### 6. Экспорт
Если требуется сохранить сертификат, выберите его и используйте экспорт в `.cer`. Экспортируется открытая часть сертификата, а не закрытый ключ.

### 7. Область действия и безопасность
- Блокировка применяется только к текущей учётной записи Windows; другие пользователи компьютера не затрагиваются.
- Программа не требует прав администратора, поскольку не изменяет хранилище `LocalMachine`.
- Приложения могут использовать собственные хранилища сертификатов. В частности, Firefox может не учитывать запись из системного хранилища.
- Не блокируйте сертификаты, назначение которых вам неизвестно. Это может нарушить доступ к сайтам, службам или приложениям в рамках текущей учётной записи.
- Перед изменениями убедитесь, что понимаете последствия и имеете разрешение управлять сертификатами своей учётной записи.

### 8. Решение проблем
- **Сертификат не отображается:** проверьте, что он установлен в хранилище текущего пользователя.
- **Файл не открывается:** проверьте формат `.cer`, `.crt`, `.der` или `.pem` и целостность файла.
- **Приложение не видит эффект блокировки:** перезапустите целевое приложение и проверьте, не использует ли оно отдельное хранилище сертификатов.
- **Программа не запускается:** проверьте совместимость Windows, наличие .NET Framework 4.x и политики запуска EXE-файлов.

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

## Detailed Usage Guide

### 1. Preparation and launch
1. Download the file from this repository's Releases page. If a SHA-256 checksum is published, compare it with the checksum for the exact release.
2. Run only builds obtained from a source you trust.
3. Open `CertBlocker-NoAdmin.exe` normally. UAC elevation is not required.

### 2. Interface language
Use the "Русский / English" selector near the top of the window. The `--lang=ru` and `--lang=en` launch parameters are also supported. The selection is not saved between launches.

### 3. Block a certificate from a file
1. Prepare a certificate in `.cer`, `.crt`, `.der`, or `.pem` format.
2. Choose the action for adding/blocking a certificate from a file.
3. Select the file and review the certificate details, if displayed.
4. Verify that it is the intended certificate, then confirm the operation.
5. The entry will be added to `CurrentUser\Disallowed`, the untrusted certificates store for the current Windows user only.

### 4. Find an installed certificate
1. Open the list of installed root certificates.
2. Locate the intended entry and review its name, issuer, and available details.
3. Where possible, compare its thumbprint with information from a trusted source.
4. Select the entry and invoke the blocking action.

### 5. Review and unblock
1. Open the list of blocked certificates.
2. Verify the details and thumbprint of the intended entry.
3. Select the certificate and use the unblock action.
4. Confirm that the entry is no longer listed as blocked.

### 6. Export
To save a certificate, select it and use the `.cer` export function. The exported file contains public certificate data, not the private key.

### 7. Scope and safety
- Blocking applies only to the current Windows account; other users on the computer are not affected.
- Administrator privileges are not required because the application does not modify the `LocalMachine` store.
- Applications may use their own certificate stores. Firefox, for example, may not use the system store entry.
- Do not block certificates whose purpose you do not understand. This may disrupt access to websites, services, or applications for the current account.
- Make sure you understand the consequences and are authorized to manage certificates in your account.

### 8. Troubleshooting
- **The certificate is not listed:** check that it is installed in the current user's store.
- **The file cannot be opened:** verify that it is a valid `.cer`, `.crt`, `.der`, or `.pem` file and that it is intact.
- **The target application appears unaffected:** restart it and check whether it uses a separate certificate store.
- **The application will not start:** check Windows compatibility, .NET Framework 4.x, and EXE execution policies.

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
