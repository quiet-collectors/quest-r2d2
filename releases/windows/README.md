# LEGO Star Wars: The Quest for R2-D2 для Windows x64

Скачайте архив ver. 0.19 и распакуйте всю папку `QuestForR2D2`. Запускайте `QuestForR2D2.exe` рядом с `UnityPlayer.dll` и `QuestForR2D2_Data`. В архив включён Mono runtime. При клонировании репозитория содержимое архива загружает Git LFS. [Скачать Windows ZIP](QuestForR2D2-Windows-x64.zip)

SHA-256 архива — `928188fc59f8894cab92b39c055a14e1450db892baa3f9d25f54dc2c57be0c20`. Размер — 84 728 366 байт. При упаковке сверены CRC и SHA-256 всех 218 файлов. Из них 214 совпали с чистой сборкой и четыре — с комплектом `Acceptance`. [Реестр файлов ver. 0.19](../../evidence/2026-12-27/windows-019/distribution.json)

Игра хранит локальную кампанию в `%USERPROFILE%\AppData\LocalLow\Quest R2D2 Restoration\The Quest for R2-D2\campaign.xml`. Для двухсеансовой проверки запустите `Acceptance\Start.cmd` и следуйте инструкции в `Acceptance\README.md`. [Проверка сохранений и автономного запуска](../../tools/acceptance-standalone/README.md)

В ver. 0.19 карта показывает число пройденных миссий выбранного героя. Игра защищает кампанию от повторного запуска. Исправлены урон дроидам, зачёт потерь союзников, управление во время паузы и сообщение о лимите REHEAL. Перед обновлением закройте старую игру. Распакуйте новую версию в отдельную папку и запустите её из того же профиля Windows. Вход в Microsoft не требуется. [Проверки](../../docs/WINDOWS_019.md) · [Как перенести сохранения (PDF)](../../output/pdf/Quest-R2D2-Saves-RU.pdf)
