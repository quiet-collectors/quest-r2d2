"""Render the additional Windows findings. Run on Windows with ReportLab and Segoe UI."""
from pathlib import Path
import os
from reportlab.pdfgen import canvas
from reportlab.lib.colors import HexColor
from reportlab.pdfbase import pdfmetrics
from reportlab.pdfbase.ttfonts import TTFont

dest = Path(__file__).resolve().parents[3] / "output/pdf/Quest-R2D2-Additional-Findings-RU.pdf"
dest.parent.mkdir(parents=True, exist_ok=True)
fonts = Path(os.environ["WINDIR"]) / "Fonts"
for face, name in (("Normal", "segoeui"), ("Bold", "segoeuib"), ("Semibold", "seguisb")):
    pdfmetrics.registerFont(TTFont(face, str(fonts / (name + ".ttf"))))

W, H = 595, 795
c = canvas.Canvas(str(dest), pagesize=(W, H), invariant=True)
c.setTitle("The Quest for R2-D2 | Три наблюдения в Windows")
c.setAuthor("Quest R2D2 Restoration")
navy, text, dim = "#10243B", "#152E45", "#475D72"
teal, cool, warm = "#036F74", "#76E3D8", "#B84424"
base = "https://github.com/quiet-collectors/quest-r2d2/blob/ver.0.15/unity-project/Assets/Recovered/Scripts/CSharp/"


def box(x, top, w, h, fill, radius=0):
    c.setFillColor(HexColor(fill))
    c.roundRect(x,H-top-h,w,h,radius,fill=1,stroke=0)


def put(x,y,s,size=11,face="Normal",color=text,limit=None):
    width = pdfmetrics.stringWidth(s,face,size)
    assert width <= (limit or W-x-25), (s,width)
    c.setFillColor(HexColor(color))
    c.setFont(face,size)
    c.drawString(x,H-y,s)
    return width


def para(y,s,limit=508,size=12,leading=18,x=42,face="Normal",color=text):
    line = ""
    for word in s.split():
        test = (line + " " + word).strip()
        if pdfmetrics.stringWidth(test,face,size)>limit:
            put(x,y,line,size,face,color,limit)
            y += leading
            line = word
        else:
            line = test
    put(x,y,line,size,face,color,limit)
    return y+leading


def header(num,category,title,summary):
    box(0,0,W,174,navy)
    box(0,0,7,174,cool)
    put(42,32,"THE QUEST FOR R2-D2    /    WINDOWS    /    ver. 0.15",10,"Bold",cool)
    put(487,32,f"0{num}   /   03",10,"Bold","#FFFFFF")
    put(42,65,category,10,"Semibold","#CBDAE9")
    put(40,103,title,24,"Bold","#FFFFFF",512)
    assert para(130,summary,size=12,leading=18,color="#F2F7FD")<=170


def table(caption, widths, labels, rows, emphasis):
    put(42,207,caption,11,"Bold",teal)
    for j, row in enumerate([labels]+rows):
        start=223+j*32
        box(42,start,511,32,("#DCE8EF" if j==0 else "#F1F6FA" if j%2 else "#EAF1F6"))
        x=54
        for i,(v,w) in enumerate(zip(row,widths)):
            mark=(j,i) in emphasis
            put(x,start+21,v,10.6,"Bold" if mark or j==0 else "Normal",warm if mark else text,w-14)
            x+=w


def body(y,title,s):
    put(42,y,title,13,"Bold",navy)
    return para(y+21,s,leading=17)+16


def footer(files):
    box(42,690,511,1,"#B8CADA")
    put(42,711,"Проверено по коду",10,"Bold",dim)
    x=42
    for name,first,last in files:
        link=f"{name}.cs   {first}-{last}"
        width=put(x,732,link,10,"Semibold",teal)
        c.linkURL(base+name+".cs#L"+str(first)+"-L"+str(last),(x,H-735,x+width,H-719),relative=0)
        x+=width+20
    put(42,768,"27.12.2026     /     Unity 6000.3.30f1     /     Миссия 1, Энакин",9,"Normal",dim)
    put(424,768,"БЕЗ ИСПРАВЛЕНИЙ",9,"Bold",teal)
    c.showPage()


header(1,"ЗВУК   /   ВСТРЕЧА С ДРОИДОМ","Пауза может прервать смену музыки",
       "Если поставить игру на паузу в начале боя, она может продолжить старую тему с нулевой громкостью. При этом игра считает, что боевая тема уже звучит.")
table("Через 2,35 секунды после начала боя",[133,190,103,85],["Сценарий","Клип на канале","Громкость","Врагов"],
      [["Без паузы","MusicCombatV3LM","0,70","1"],["После паузы","Тема исследования","0,00","1"]],{(2,2)})
y=para(346,"В обоих запусках дроид оставался в бою. Разница уже была видна на отметке 1,85 с.",size=10.5,color=dim,leading=15)
y=body(y+25,"Как повторить","Дождаться музыки исследования и приблизиться к дроиду. Примерно через 0,3 с после начала боя нажать P. Через 0,4 с продолжить игру, оставаясь рядом с тем же врагом. Для сравнения повторить встречу без паузы.")
y=body(y,"Что произошло в тесте","Перед паузой игра уже записала идентификатор боевой темы и запланировала смену клипа. При паузе очередь переходов опустела. После продолжения позиция старого клипа менялась, а его громкость осталась на нуле.")
y=body(y,"Границы проверки","В двух отдельных тестах игрока перемещали к дроиду программно. Бой начинал игровой ИИ. Измеряли состояние AudioSource без прослушивания. Этот сценарий объясняет тишину после паузы, но не все случаи отсутствия музыки.")
assert y<=695,y
footer([("SoundManager",163,247),("PlayerStateMaster",265,285)])
header(2,"ЗВУК   /   НАСТРОЙКИ","Гул корабля не следует за Master",
       "После снижения общей громкости до нуля музыка замолкает. У уже запущенного фонового канала корабля сохраняется прежний уровень.")
table("Значения в игре по шкале от 0 до 1",[234,75,94,108],["Момент","Master","Музыка","Фон корабля"],
      [["До открытия настроек","1,00","0,70","0,20"],["После продолжения игры","0,00","0,00","0,20"],["После перезапуска фона","0,00","0,00","0,00"]],{(2,3)})
y=para(375,"Громкость указана по параметрам Unity. Это не измерение громкости у динамиков.",size=10.5,color=dim,leading=15)
y=body(y+20,"Как повторить","В первой комнате корабля дождаться фонового гула. Открыть паузу клавишей P, перейти в Options, уменьшить Master до минимума и продолжить игру. Остаться в той же комнате.")
y=body(y,"Что произошло в тесте","У канала ShipInteriorLoop сохранился коэффициент 0,20. Между двумя замерами позиция выросла со 156 172 до 165 580 отсчётов. Диагностический повторный запуск того же фона через PlayBackground сразу дал 0,00.")
y=body(y,"Где расходятся значения","Меню меняет Master, Music и Fx. Фоновый канал при продолжении запускается с прежним уровнем. Новый коэффициент применяется при следующем запуске фона. Системную громкость Windows в тесте не меняли.")
assert y<=695,y
footer([("GuiPauseManager",565,573),("SoundManager",37,88),("SoundManager",163,211)])
header(3,"ОЧКИ   /   ЭКРАН ПОБЕДЫ","Таймер на нуле, очки убывают",
       "После 20 минут таймер останавливается на 00:00, а вклад времени в итог продолжает снижаться. По коду нельзя установить, был ли такой штраф задуман.")
table("Как игра пересчитывает время",[175,154,182],["Прошло секунд","На экране","Баллы за время"],
      [["60,00","19:00","1 140"],["60,25","19:00","1 139"],["1 200,00","00:00","0"],["1 205,25","00:00","-5"]],{(2,2),(4,2)})
box(42,398,511,63,"#DCF3EF",6)
put(56,419,"ИТОГ НА ЭКРАНЕ ПОБЕДЫ",9,"Bold",teal)
put(56,445,"750 за жизни  +  0 за кристаллы  −  6 за время  =  744",15,"Bold",navy)
y=body(492,"Как проверяли","В отдельном профиле подставили несколько значений прошедшего времени. Затем выполнили цель и вызвали выход через игровые обработчики. К моменту подсчёта прошло 1 206,276 условной секунды. В файле сохранения тоже оказалось 744 очка.")
y=body(y,"Как повторить в игре","Перед выходом из миссии дождаться 00:00 и подождать ещё 5-10 секунд без паузы. На экране победы сравнить оставшееся время с баллами. Таймер ограничен нулём и округляет прошедшие секунды вниз. Подсчёт очков отбрасывает дробную часть уже после вычитания и допускает отрицательный результат.")
assert y<=695,y
footer([("ScoreManager",44,87),("GuiResultsWinManager",324,354),("LevelProgress",202,217)])
c.save()
print(dest)
