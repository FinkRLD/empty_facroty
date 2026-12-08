# empty_facroty

Disables factory production in Nuclear Option 0.34.6 (BepInEx 5).

Плагин для Nuclear Option 0.34.6 и BepInEx 5. Отключает выпуск самолётов, наземной техники и боеголовок на фабриках обеих сторон (режим `None`). Не удаляет здания и не меняет стартовые запасы или файлы миссий.

## Установка

1. Скачайте [`empty_facroty.dll`](https://github.com/FinkRLD/empty_facroty/releases/latest/download/empty_facroty.dll).
2. Скопируйте DLL в папку `BepInEx\plugins` в каталоге игры.
3. Перезапустите игру. При успешной загрузке в `BepInEx\LogOutput.log` появится `Factory production disabled (None).`

В сетевой игре нужен плагин на стороне хоста. Для удаления уберите `empty_facroty.dll` из `BepInEx\plugins` и перезапустите игру.

## Сборка

Укажите путь к установленной игре с BepInEx 5 и запустите сборку из папки репозитория:

```powershell
dotnet build -c Release '-p:NuclearOptionDirectory=C:\Games\Nuclear Option'
```

Проект использует локальные DLL игры и BepInEx. Результат сборки: `bin/Release/netstandard2.1/empty_facroty.dll`.
