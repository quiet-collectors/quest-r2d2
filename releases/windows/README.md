# LEGO Star Wars: The Quest for R2-D2 для Windows x64

Скачайте архив Player 10 и распакуйте всю папку `QuestForR2D2`. Запускайте `QuestForR2D2.exe` рядом с `UnityPlayer.dll` и `QuestForR2D2_Data`. В архив включён Mono runtime. При клонировании репозитория содержимое архива загружает Git LFS. [Скачать Windows ZIP](QuestForR2D2-Windows-x64.zip)

SHA-256 архива — `3a8fc28771588fefd1016fe8cafa4759480396d79422fce6c2105b71c2c415ee`. Размер — 84 725 907 байт. При упаковке проверены CRC и SHA-256 всех 218 файлов. Из них 214 совпали с чистой сборкой и четыре — с комплектом `Acceptance`. [Реестр файлов Player 10](../../evidence/2026-12-11/stage2-player/player10-distribution.json)

Игра хранит локальную кампанию в `%USERPROFILE%\AppData\LocalLow\Quest R2D2 Restoration\The Quest for R2-D2\campaign.xml`. Для двухсеансовой проверки запустите `Acceptance\Start.cmd` и следуйте инструкции в `Acceptance\README.md`. [Проверка сохранений и автономного запуска](../../tools/acceptance-standalone/README.md)

При упаковке Player 10 получил статус кандидата. Результаты реального прохождения и повторного запуска записываются отдельно. [Состояние восстановления](../../docs/STATUS.md)
