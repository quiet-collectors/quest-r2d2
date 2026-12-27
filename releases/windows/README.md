# LEGO Star Wars: The Quest for R2-D2 для Windows x64

Скачайте архив ver. 0.16 и распакуйте всю папку `QuestForR2D2`. Запускайте `QuestForR2D2.exe` рядом с `UnityPlayer.dll` и `QuestForR2D2_Data`. В архив включён Mono runtime. При клонировании репозитория содержимое архива загружает Git LFS. [Скачать Windows ZIP](QuestForR2D2-Windows-x64.zip)

SHA-256 архива — `51aa2744e58c60194e9b6bacbbafadc49b2fd4770904c6e2ee586bd1041c8583`. Размер — 84 726 973 байт. При упаковке сверены CRC и SHA-256 всех 218 файлов. Из них 214 совпали с чистой сборкой и четыре — с комплектом `Acceptance`. [Реестр файлов ver. 0.16](../../evidence/2026-12-27/windows/distribution.json)

Игра хранит локальную кампанию в `%USERPROFILE%\AppData\LocalLow\Quest R2D2 Restoration\The Quest for R2-D2\campaign.xml`. Для двухсеансовой проверки запустите `Acceptance\Start.cmd` и следуйте инструкции в `Acceptance\README.md`. [Проверка сохранений и автономного запуска](../../tools/acceptance-standalone/README.md)

В ver. 0.16 после рывка во время удара с вращением персонаж снова бежит лицом вперёд. Обломки камней и антенн исчезают через три секунды игрового времени. Для обновления распакуйте игру в отдельную папку и запустите её из той же учётной записи Windows. [Кадры до и после исправления](../../docs/COMBAT_AND_DEBRIS.md) · [Проверка сохранения](../../evidence/2026-12-27/windows/profile-update.json) · [Объём проверок](../../docs/STATUS.md)
