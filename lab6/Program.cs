using System;
using System.Collections.Generic;
using System.Threading;

#region ===== Общие интерфейсы =====

// Интерфейс для всех отрисовываемых элементов
public interface IDrawable
{
    void Draw();
}

#endregion

#region ===== Этап 1: Flyweight (Characters) =====

/// Flyweight: хранит ВНУТРЕННЕЕ (разделяемое) состояние символа
public class Character
{
    private readonly char _symbol;     // внутреннее
    private readonly string _font;     // внутреннее
    private readonly int _fontSize;    // внутреннее

    public Character(char symbol, string font, int fontSize)
    {
        _symbol = symbol;
        _font = font;
        _fontSize = fontSize;
    }

    // ВНЕШНЕЕ состояние (координаты) передаём параметрами
    public void Draw(int positionX, int positionY)
    {
        Console.WriteLine($"'{_symbol}' font={_font} size={_fontSize} at ({positionX},{positionY})");
    }
}

public class CharacterFactory
{
    private readonly Dictionary<string, Character> _characters = new();

    public Character GetCharacter(char symbol, string font, int fontSize)
    {
        // Ключ должен однозначно определять внутреннее состояние
        string key = $"{symbol}|{font}|{fontSize}";

        if (!_characters.ContainsKey(key))
        {
            _characters[key] = new Character(symbol, font, fontSize);
            Console.WriteLine($"Creating new character: {key}");
        }

        return _characters[key];
    }

    public int GetCount() => _characters.Count;
}

#endregion

#region ===== Этап 2: Proxy (Images) =====

public interface IImage : IDrawable
{
    int GetWidth();
    int GetHeight();
}

// Реальный объект (тяжёлое изображение)
public class HighResolutionImage : IImage
{
    private readonly string _filename;
    private int _width;
    private int _height;

    public HighResolutionImage(string filename)
    {
        _filename = filename;
        Console.Write($"Загрузка {_filename}... ");
        LoadFromDisk();
    }

    private void LoadFromDisk()
    {
        Thread.Sleep(1000); // имитация долгой загрузки
        _width = 1920;
        _height = 1080;
        Console.WriteLine($"загружено ({_width}x{_height})");
    }

    public void Draw()
    {
        Console.WriteLine($"Отрисовка изображения {_filename}");
    }

    public int GetWidth() => _width;
    public int GetHeight() => _height;
}

// Proxy (заместитель)
public class ImageProxy : IImage
{
    private readonly string _filename;
    private HighResolutionImage? _realImage;

    public ImageProxy(string filename)
    {
        _filename = filename;
        Console.WriteLine($"Создан proxy для {_filename}");
    }

    private void EnsureLoaded()
    {
        if (_realImage == null)
        {
            _realImage = new HighResolutionImage(_filename);
        }
    }

    public void Draw()
    {
        EnsureLoaded();
        _realImage!.Draw();
    }

    public int GetWidth()
    {
        EnsureLoaded();
        return _realImage!.GetWidth();
    }

    public int GetHeight()
    {
        EnsureLoaded();
        return _realImage!.GetHeight();
    }
}

#endregion

#region ===== Этап 3: Bridge (Rendering + Figures) =====

// Реализатор (способ отрисовки)
public interface IRenderingEngine
{
    void BeginRender();
    void EndRender();
    void RenderRectangle(float x, float y, float width, float height);
    void RenderEllipse(float x, float y, float radiusX, float radiusY);
    void RenderLine(float x1, float y1, float x2, float y2);
}

// Конкретная реализация 1: экранный рендеринг
public class ScreenRenderer : IRenderingEngine
{
    public void BeginRender() => Console.WriteLine("[Screen] Начало рендеринга");
    public void EndRender() => Console.WriteLine("[Screen] Конец рендеринга");

    public void RenderRectangle(float x, float y, float width, float height) =>
        Console.WriteLine($"[Screen] Прямоугольник ({x},{y}) размер {width}x{height}");

    public void RenderEllipse(float x, float y, float radiusX, float radiusY) =>
        Console.WriteLine($"[Screen] Эллипс ({x},{y}) радиусы {radiusX},{radiusY}");

    public void RenderLine(float x1, float y1, float x2, float y2) =>
        Console.WriteLine($"[Screen] Линия от ({x1},{y1}) до ({x2},{y2})");
}

// Конкретная реализация 2: печать
public class PrintRenderer : IRenderingEngine
{
    public void BeginRender() => Console.WriteLine("[Print] Начало рендеринга");
    public void EndRender() => Console.WriteLine("[Print] Конец рендеринга");

    public void RenderRectangle(float x, float y, float width, float height) =>
        Console.WriteLine($"[Print] Прямоугольник ({x},{y}) размер {width}x{height}");

    public void RenderEllipse(float x, float y, float radiusX, float radiusY) =>
        Console.WriteLine($"[Print] Эллипс ({x},{y}) радиусы {radiusX},{radiusY}");

    public void RenderLine(float x1, float y1, float x2, float y2) =>
        Console.WriteLine($"[Print] Линия от ({x1},{y1}) до ({x2},{y2})");
}

// Абстракция: геометрическая фигура
public abstract class GraphicObject : IDrawable
{
    protected readonly IRenderingEngine _engine;

    protected GraphicObject(IRenderingEngine engine)
    {
        _engine = engine;
    }

    public abstract void Draw();
    public abstract void Move(float dx, float dy);
}

public class Rectangle : GraphicObject
{
    private float _x, _y, _w, _h;

    public Rectangle(IRenderingEngine engine, float x, float y, float width, float height)
        : base(engine)
    {
        _x = x; _y = y; _w = width; _h = height;
    }

    public override void Draw() => _engine.RenderRectangle(_x, _y, _w, _h);

    public override void Move(float dx, float dy)
    {
        _x += dx; _y += dy;
    }
}

public class Ellipse : GraphicObject
{
    private float _x, _y, _rx, _ry;

    public Ellipse(IRenderingEngine engine, float x, float y, float radiusX, float radiusY)
        : base(engine)
    {
        _x = x; _y = y; _rx = radiusX; _ry = radiusY;
    }

    public override void Draw() => _engine.RenderEllipse(_x, _y, _rx, _ry);

    public override void Move(float dx, float dy)
    {
        _x += dx; _y += dy;
    }
}

public class Line : GraphicObject
{
    private float _x1, _y1, _x2, _y2;

    public Line(IRenderingEngine engine, float x1, float y1, float x2, float y2)
        : base(engine)
    {
        _x1 = x1; _y1 = y1; _x2 = x2; _y2 = y2;
    }

    public override void Draw() => _engine.RenderLine(_x1, _y1, _x2, _y2);

    public override void Move(float dx, float dy)
    {
        _x1 += dx; _y1 += dy;
        _x2 += dx; _y2 += dy;
    }
}

#endregion

#region ===== Этап 4: Decorator =====

public abstract class DrawableDecorator : IDrawable
{
    protected readonly IDrawable _wrappee;

    protected DrawableDecorator(IDrawable wrappee)
    {
        _wrappee = wrappee;
    }

    public virtual void Draw()
    {
        _wrappee.Draw();
    }
}

// Декоратор рамки
public class BorderDecorator : DrawableDecorator
{
    private readonly int _borderWidth;

    public BorderDecorator(IDrawable wrappee, int borderWidth) : base(wrappee)
    {
        _borderWidth = borderWidth;
    }

    public override void Draw()
    {
        base.Draw();
        Console.Write($" [Рамка толщиной {_borderWidth}]");
    }
}

// Декоратор тени
public class ShadowDecorator : DrawableDecorator
{
    private readonly int _shadowSize;

    public ShadowDecorator(IDrawable wrappee, int shadowSize) : base(wrappee)
    {
        _shadowSize = shadowSize;
    }

    public override void Draw()
    {
        base.Draw();
        Console.Write($" [Тень size={_shadowSize}]");
    }
}

// Декоратор прозрачности
public class OpacityDecorator : DrawableDecorator
{
    private readonly float _opacity; // 0..1

    public OpacityDecorator(IDrawable wrappee, float opacity) : base(wrappee)
    {
        _opacity = opacity;
    }

    public override void Draw()
    {
        base.Draw();
        Console.Write($" [Прозрачность={_opacity:0.00}]");
    }
}

#endregion

#region ===== Document / Page =====

public class Page
{
    private readonly List<IDrawable> _drawables = new();

    public void Add(IDrawable drawable) => _drawables.Add(drawable);

    public void Render()
    {
        foreach (var d in _drawables)
        {
            d.Draw();
            Console.WriteLine(); // новая строка после каждого объекта
        }
    }
}

public class Document
{
    private readonly List<Page> _pages = new();
    private readonly IRenderingEngine _engine;

    public Document(IRenderingEngine engine)
    {
        _engine = engine;
    }

    public Page CreatePage()
    {
        var page = new Page();
        _pages.Add(page);
        return page;
    }

    public void RenderAll()
    {
        _engine.BeginRender();
        for (int i = 0; i < _pages.Count; i++)
        {
            Console.WriteLine($"\n--- Страница {i + 1} ---");
            _pages[i].Render();
        }
        _engine.EndRender();
    }
}

#endregion

public class Program
{
    public static void Main()
    {
        // =========================
        // Демонстрация Flyweight отдельно
        // =========================
        Console.WriteLine("=== Flyweight demo (Characters) ===");
        var factory = new CharacterFactory();

        string text = "HELLO HELLO";
        string font = "Arial";
        int fontSize = 14;

        int x = 0, y = 0;
        foreach (char c in text)
        {
            if (c == ' ')
            {
                x += 1;
                continue;
            }

            var ch = factory.GetCharacter(c, font, fontSize); // внутреннее состояние
            ch.Draw(x, y);                                    // внешнее состояние
            x += 1;
        }

        Console.WriteLine($"Unique flyweights created: {factory.GetCount()}");
        Console.WriteLine();

        // =========================
        // Демонстрация Proxy + Bridge + Decorator + Document
        // =========================
        Console.WriteLine("=== Document demo (Proxy + Bridge + Decorator) ===");

        IRenderingEngine engine = new ScreenRenderer();
        var doc = new Document(engine);

        var page1 = doc.CreatePage();

        // Bridge: фигуры + движок
        IDrawable rect = new Rectangle(engine, 10, 10, 100, 50);
        IDrawable ellipse = new Ellipse(engine, 50, 40, 20, 10);
        IDrawable line = new Line(engine, 0, 0, 200, 100);

        // Decorator: добавляем эффекты динамически
        rect = new BorderDecorator(rect, 2);
        rect = new ShadowDecorator(rect, 5);

        ellipse = new OpacityDecorator(ellipse, 0.5f);

        line = new ShadowDecorator(new BorderDecorator(line, 1), 3);

        page1.Add(rect);
        page1.Add(ellipse);
        page1.Add(line);

        // Proxy: тяжёлое изображение (ленивая загрузка)
        IImage img = new ImageProxy("photo_4k.png");
        // Пока не вызываем Draw/GetWidth/GetHeight — загрузки нет

        // Добавим изображение в документ (оно тоже IDrawable)
        IDrawable decoratedImg = new BorderDecorator(new OpacityDecorator(img, 0.8f), 4);
        page1.Add(decoratedImg);

        // Рендер документа -> тут произойдёт реальная загрузка изображения
        doc.RenderAll();

        Console.WriteLine("\n=== Same figures on Print renderer (Bridge check) ===");
        IRenderingEngine printEngine = new PrintRenderer();
        var printDoc = new Document(printEngine);
        var p = printDoc.CreatePage();

        p.Add(new Rectangle(printEngine, 10, 10, 100, 50));
        p.Add(new BorderDecorator(new Ellipse(printEngine, 50, 40, 20, 10), 2));
        p.Add(new Line(printEngine, 0, 0, 200, 100));

        printDoc.RenderAll();
    }
}