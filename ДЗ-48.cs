using System;
using System.Collections.Generic;

namespace ZooApp
{
    public abstract class Animal
    {
        private string _name;
        private string _gender;

        public Animal(string name, string gender)
        {
            _name = name;
            _gender = gender;
        }

        public string Name => _name;
        public string Gender => _gender;

        public abstract string MakeSound();

        public virtual string GetInfo()
        {
            return $"{_name} ({_gender})";
        }
    }

    public class Lion : Animal
    {
        public Lion(string name, string gender) : base(name, gender) { }

        public override string MakeSound()
        {
            return "Ррррр! Я лев - царь зверей!";
        }

        public override string GetInfo()
        {
            return $"Лев {base.GetInfo()}";
        }
    }

    public class Monkey : Animal
    {
        public Monkey(string name, string gender) : base(name, gender) { }

        public override string MakeSound()
        {
            return "У-у-у-а-а-а! Дайте бананов!";
        }

        public override string GetInfo()
        {
            return $"Обезьяна {base.GetInfo()}";
        }
    }

    public class Penguin : Animal
    {
        public Penguin(string name, string gender) : base(name, gender) { }

        public override string MakeSound()
        {
            return "Кря-кря! Люблю холод!";
        }

        public override string GetInfo()
        {
            return $"Пингвин {base.GetInfo()}";
        }
    }

    public class Giraffe : Animal
    {
        public Giraffe(string name, string gender) : base(name, gender) { }

        public override string MakeSound()
        {
            return "Хрум-хрум! Листья вкусные!";
        }

        public override string GetInfo()
        {
            return $"Жираф {base.GetInfo()}";
        }
    }

    public class Snake : Animal
    {
        public Snake(string name, string gender) : base(name, gender) { }

        public override string MakeSound()
        {
            return "Шшшшшш... Осторожно, я ядовита!";
        }

        public override string GetInfo()
        {
            return $"Змея {base.GetInfo()}";
        }
    }

    public class Aviary
    {
        private string _name;
        private string _description;
        private string _biome;
        private List<Animal> _animals;

        public Aviary(string name, string description, string biome)
        {
            _name = name;
            _description = description;
            _biome = biome;
            _animals = new List<Animal>();
        }

        public string Name => _name;
        public string Description => _description;
        public string Biome => _biome;
        public int AnimalCount => _animals.Count;
        public IReadOnlyList<Animal> Animals => _animals.AsReadOnly();

        public bool TryAddAnimal(Animal animal)
        {
            _animals.Add(animal);
            return true;
        }

        public void DisplayInfo()
        {
            Console.Clear();
            Console.WriteLine($"========== {_name} ==========");
            Console.WriteLine($"Биом: {_biome}");
            Console.WriteLine($"Описание: {_description}");
            Console.WriteLine($"\nЖивотные в вольере: {_animals.Count}");
            Console.WriteLine("-----------------------------");

            if (_animals.Count == 0)
            {
                Console.WriteLine("Вольер пуст");
            }
            else
            {
                foreach (var currentAnimal in _animals)
                {
                    Console.WriteLine($"• {currentAnimal.GetInfo()}");
                }

                Console.WriteLine("\nЗвуки вольера:");

                foreach (var currentAnimal in _animals)
                {
                    Console.WriteLine($"  {currentAnimal.GetInfo()}: {currentAnimal.MakeSound()}");
                }
            }

            Console.WriteLine("\n-----------------------------");
            Console.WriteLine("Нажмите любую клавишу, чтобы вернуться в меню...");
            Console.ReadKey();
        }
    }

    public class ZooManager
    {
        private List<Aviary> _aviaries;
        private bool _isRunning;

        public ZooManager()
        {
            _aviaries = new List<Aviary>();
            _isRunning = false;
            InitializeZoo();
        }

        private void InitializeZoo()
        {
            const int MinimumAviaryCount = 4;

            var lionAviary = new Aviary(
                "Вольер львов",
                "Просторный вольер с имитацией саванны, оборудованный скалами и водоемом",
                "Саванна"
            );
            lionAviary.TryAddAnimal(new Lion("Гена", "Самец"));
            lionAviary.TryAddAnimal(new Lion("Оля", "Самка"));
            lionAviary.TryAddAnimal(new Lion("Толя", "Самец"));

            var monkeyAviary = new Aviary(
                "Обезьянник",
                "Вольер с высокими деревьями, канатами и качелями для приматов",
                "Тропический лес"
            );
            monkeyAviary.TryAddAnimal(new Monkey("Чита", "Самка"));
            monkeyAviary.TryAddAnimal(new Monkey("Кинг-Конг", "Самец"));
            monkeyAviary.TryAddAnimal(new Monkey("Абу", "Самец"));
            monkeyAviary.TryAddAnimal(new Monkey("Маришка", "Самка"));

            var penguinAviary = new Aviary(
                "Пингвинарий",
                "Холодный вольер с бассейном и имитацией антарктического льда",
                "Антарктика"
            );
            penguinAviary.TryAddAnimal(new Penguin("Пингви", "Самец"));
            penguinAviary.TryAddAnimal(new Penguin("Гвен", "Самка"));
            penguinAviary.TryAddAnimal(new Penguin("Чилл", "Самец"));

            var giraffeAviary = new Aviary(
                "Загон жирафов",
                "Высокий вольер с деревьями и специальными кормушками",
                "Саванна"
            );
            giraffeAviary.TryAddAnimal(new Giraffe("Джерри", "Самец"));
            giraffeAviary.TryAddAnimal(new Giraffe("Мелисса", "Самка"));

            var snakeAviary = new Aviary(
                "Террариум змей",
                "Теплый вольер с контролем температуры и влажности",
                "Тропики"
            );
            snakeAviary.TryAddAnimal(new Snake("Каа", "Самка"));
            snakeAviary.TryAddAnimal(new Snake("Нага", "Самец"));

            _aviaries.Add(lionAviary);
            _aviaries.Add(monkeyAviary);
            _aviaries.Add(penguinAviary);
            _aviaries.Add(giraffeAviary);
            _aviaries.Add(snakeAviary);

            if (_aviaries.Count < MinimumAviaryCount)
            {
                Console.WriteLine($"Ошибка: создано только {_aviaries.Count} вольеров, минимально требуется {MinimumAviaryCount}");
            }
        }

        private void DisplayMenu()
        {
            Console.Clear();
            Console.WriteLine("===================================");
            Console.WriteLine("       ДОБРО ПОЖАЛОВАТЬ В ЗООПАРК!");
            Console.WriteLine("===================================\n");
            Console.WriteLine("Выберите вольер для посещения:\n");

            for (int index = 0; index < _aviaries.Count; index++)
            {
                Console.WriteLine($"{index + 1}. {_aviaries[index].Name}");
            }

            Console.WriteLine($"\n{_aviaries.Count + 1}. Выйти из программы");
            Console.WriteLine("\n===================================");
        }

        private void HandleMenuSelection()
        {
            const int ExitOptionOffset = 1;

            while (_isRunning)
            {
                DisplayMenu();
                Console.Write("Ваш выбор: ");

                string userInput = Console.ReadLine();

                if (int.TryParse(userInput, out int userChoice))
                {
                    if (userChoice >= 1 && userChoice <= _aviaries.Count)
                    {
                        _aviaries[userChoice - 1].DisplayInfo();
                    }
                    else if (userChoice == _aviaries.Count + ExitOptionOffset)
                    {
                        _isRunning = false;
                        ShowExitMessage();
                    }
                    else
                    {
                        ShowInvalidChoiceMessage();
                    }
                }
                else
                {
                    ShowInvalidInputMessage();
                }
            }
        }

        private void ShowInvalidChoiceMessage()
        {
            Console.WriteLine("\nНеверный выбор. Пожалуйста, выберите номер из меню.");
            Console.WriteLine("Нажмите любую клавишу для продолжения...");
            Console.ReadKey();
        }

        private void ShowInvalidInputMessage()
        {
            Console.WriteLine("\nПожалуйста, введите число.");
            Console.WriteLine("Нажмите любую клавишу для продолжения...");
            Console.ReadKey();
        }

        private void ShowExitMessage()
        {
            Console.Clear();
            Console.WriteLine("Спасибо за посещение нашего зоопарка!");
            Console.WriteLine("До свидания!");
        }

        public void Run()
        {
            _isRunning = true;
            HandleMenuSelection();
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            ZooManager zooManager = new ZooManager();
            zooManager.Run();
        }
    }
}