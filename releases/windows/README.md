# LEGO Star Wars: The Quest for R2-D2 для Windows x64

Скачайте архив ver. 0.17 и распакуйте всю папку `QuestForR2D2`. Запускайте `QuestForR2D2.exe` рядом с `UnityPlayer.dll` и `QuestForR2D2_Data`. В архив включён Mono runtime. При клонировании репозитория содержимое архива загружает Git LFS. [Скачать Windows ZIP](QuestForR2D2-Windows-x64.zip)

SHA-256 архива — `9ce64674237a956f6f9781a90fe80a92275a2d40fbbd6d00c24749a3d86cc950`. Размер — 84 727 350 байт. При упаковке сверены CRC и SHA-256 всех 218 файлов. Из них 214 совпали с чистой сборкой и четыре — с комплектом `Acceptance`. [Реестр файлов ver. 0.17](../../evidence/2026-12-27/windows-017/distribution.json)

Игра хранит локальную кампанию в `%USERPROFILE%\AppData\LocalLow\Quest R2D2 Restoration\The Quest for R2-D2\campaign.xml`. Для двухсеансовой проверки запустите `Acceptance\Start.cmd` и следуйте инструкции в `Acceptance\README.md`. [Проверка сохранений и автономного запуска](../../tools/acceptance-standalone/README.md)

В ver. 0.17 пауза сохраняет переход к боевой музыке. Ползунок Master регулирует уже звучащий фон корабля и планеты. Правила начисления очков остались прежними. Для обновления распакуйте игру в отдельную папку и запустите её из той же учётной записи Windows. [Проверка звука](../../docs/AUDIO_PAUSE.md) · [Проверка сохранения](../../evidence/2026-12-27/windows-017/profile-update.json) · [Объём проверок](../../docs/STATUS.md)
