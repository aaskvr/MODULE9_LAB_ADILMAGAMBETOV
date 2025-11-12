using System;
using System.Collections.Generic;

public class AudioSystem
{
    public void TurnOn() => Console.WriteLine("Аудиосистема включена.");
    public void SetVolume(int level) => Console.WriteLine($"Громкость: {level}");
    public void TurnOff() => Console.WriteLine("Аудиосистема выключена.");
}

public class VideoProjector
{
    public void TurnOn() => Console.WriteLine("Проектор включён.");
    public void SetResolution(string res) => Console.WriteLine($"Разрешение: {res}");
    public void TurnOff() => Console.WriteLine("Проектор выключен.");
}

public class LightingSystem
{
    public void TurnOn() => Console.WriteLine("Свет включён.");
    public void SetBrightness(int level) => Console.WriteLine($"Яркость: {level}");
    public void TurnOff() => Console.WriteLine("Свет выключен.");
}

public class HomeTheaterFacade
{
    private AudioSystem audio;
    private VideoProjector video;
    private LightingSystem light;

    public HomeTheaterFacade(AudioSystem a, VideoProjector v, LightingSystem l)
    {
        audio = a;
        video = v;
        light = l;
    }

    public void StartMovie()
    {
        Console.WriteLine("\n=== Запуск фильма ===");
        light.TurnOn();
        light.SetBrightness(5);
        audio.TurnOn();
        audio.SetVolume(8);
        video.TurnOn();
        video.SetResolution("HD");
        Console.WriteLine("Фильм запущен!\n");
    }

    public void EndMovie()
    {
        Console.WriteLine("=== Завершение фильма ===");
        video.TurnOff();
        audio.TurnOff();
        light.TurnOff();
        Console.WriteLine("Просмотр завершён.\n");
    }
}

public abstract class FileSystemComponent
{
    protected string name;
    public FileSystemComponent(string n) { name = n; }
    public abstract void Display(int depth);
    public virtual void Add(FileSystemComponent c) { }
    public virtual void Remove(FileSystemComponent c) { }
}

public class File : FileSystemComponent
{
    public File(string n) : base(n) { }
    public override void Display(int depth)
    {
        Console.WriteLine(new string('-', depth) + " Файл: " + name);
    }
}

public class Directory : FileSystemComponent
{
    private List<FileSystemComponent> children = new List<FileSystemComponent>();
    public Directory(string n) : base(n) { }

    public override void Add(FileSystemComponent c) => children.Add(c);
    public override void Remove(FileSystemComponent c) => children.Remove(c);

    public override void Display(int depth)
    {
        Console.WriteLine(new string('-', depth) + " Папка: " + name);
        foreach (var child in children)
            child.Display(depth + 2);
    }
}

class Program
{
    static void Main(string[] args)
    {
        // === Фасад ===
        AudioSystem audio = new AudioSystem();
        VideoProjector video = new VideoProjector();
        LightingSystem light = new LightingSystem();

        HomeTheaterFacade theater = new HomeTheaterFacade(audio, video, light);
        theater.StartMovie();
        theater.EndMovie();

        // === Компоновщик ===
        Directory root = new Directory("Root");
        File file1 = new File("File1.txt");
        File file2 = new File("File2.txt");
        Directory sub = new Directory("SubFolder");
        File subfile = new File("Photo.png");

        root.Add(file1);
        root.Add(file2);
        sub.Add(subfile);
        root.Add(sub);

        Console.WriteLine("\n=== Структура файловой системы ===");
        root.Display(1);
    }
}
