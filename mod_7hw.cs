using System;
using System.Collections.Generic;

// 1 командный шаблое
interface ICommand
{
    void Execute();
    void Undo();
}



class Light
{
    public void On() => Console.WriteLine("Свет включен");
    public void Off() => Console.WriteLine("Свет выключен");
}

class Door
{
    public void Open() => Console.WriteLine("Дверь открыта");
    public void Close() => Console.WriteLine("Дверь закрыта");
}

class Thermostat
{
    private int temperature = 20;

    public void Increase()
    {
        temperature++;
        Console.WriteLine("Температура увеличена до " + temperature);
    }

    public void Decrease()
    {
        temperature--;
        Console.WriteLine("Температура уменьшена до " + temperature);
    }
}

class TV
{
    public void On() => Console.WriteLine("Телевизор включен");
    public void Off() => Console.WriteLine("Телевизор выключен");
}


class LightOnCommand : ICommand
{
    private Light light;

    public LightOnCommand(Light l) { light = l; }

    public void Execute() { light.On(); }
    public void Undo() { light.Off(); }
}

class LightOffCommand : ICommand
{
    private Light light;

    public LightOffCommand(Light l) { light = l; }

    public void Execute() { light.Off(); }
    public void Undo() { light.On(); }
}

class DoorOpenCommand : ICommand
{
    private Door door;

    public DoorOpenCommand(Door d) { door = d; }

    public void Execute() { door.Open(); }
    public void Undo() { door.Close(); }
}

class DoorCloseCommand : ICommand
{
    private Door door;

    public DoorCloseCommand(Door d) { door = d; }

    public void Execute() { door.Close(); }
    public void Undo() { door.Open(); }
}

class TempUpCommand : ICommand
{
    private Thermostat thermostat;

    public TempUpCommand(Thermostat t) { thermostat = t; }

    public void Execute() { thermostat.Increase(); }
    public void Undo() { thermostat.Decrease(); }
}

class TempDownCommand : ICommand
{
    private Thermostat thermostat;

    public TempDownCommand(Thermostat t) { thermostat = t; }

    public void Execute() { thermostat.Decrease(); }
    public void Undo() { thermostat.Increase(); }
}


class TVOnCommand : ICommand
{
    private TV tv;

    public TVOnCommand(TV t) { tv = t; }

    public void Execute() { tv.On(); }
    public void Undo() { tv.Off(); }
}



class Invoker
{
    private Stack<ICommand> history = new Stack<ICommand>();

    public void ExecuteCommand(ICommand command)
    {
        command.Execute();
        history.Push(command);
    }

    public void UndoCommand()
    {
        if (history.Count == 0)
        {
            Console.WriteLine("Нет команды для отмены.");
            return;
        }

        ICommand last = history.Pop();
        last.Undo();
    }
}



class Program
{
    static void Main()
    {
        Invoker remote = new Invoker();

        Light light = new Light();
        Door door = new Door();
        Thermostat thermostat = new Thermostat();
        TV tv = new TV();

        ICommand lightOn = new LightOnCommand(light);
        ICommand doorOpen = new DoorOpenCommand(door);
        ICommand tempUp = new TempUpCommand(thermostat);
        ICommand tvOn = new TVOnCommand(tv);

        remote.ExecuteCommand(lightOn);
        remote.ExecuteCommand(doorOpen);
        remote.ExecuteCommand(tempUp);
        remote.ExecuteCommand(tvOn);

        Console.WriteLine("Отмена последней команды:");
        remote.UndoCommand();

        Console.WriteLine("Отмена еще одной команды:");
        remote.UndoCommand();
    }

    //2 шаблонный метод




    abstract class Beverage
    {
        public void PrepareRecipe()
        {
            BoilWater();
            Brew();
            PourInCup();

            if (CustomerWantsCondiments())
            {
                AddCondiments();
            }
        }

        protected void BoilWater()
        {
            Console.WriteLine("Кипятим воду");
        }

        protected void PourInCup()
        {
            Console.WriteLine("Наливаем в чашку");
        }

        protected abstract void Brew();
        protected abstract void AddCondiments();


        protected virtual bool CustomerWantsCondiments()
        {
            return true;
        }
    }


    class Tea : Beverage
    {
        protected override void Brew()
        {
            Console.WriteLine("Завариваем чайный пакетик");
        }

        protected override void AddCondiments()
        {
            Console.WriteLine("Добавляем лимон");
        }
    }


    class Coffee : Beverage
    {
        protected override void Brew()
        {
            Console.WriteLine("Завариваем молотый кофе");
        }

        protected override void AddCondiments()
        {
            Console.WriteLine("Добавляем сахар и молоко");
        }

        protected override bool CustomerWantsCondiments()
        {
            Console.Write("Добавить сахар и молоко? (y/n): ");
            string answer = Console.ReadLine();

            if (answer == null) return false;

            answer = answer.ToLower();

            if (answer == "y") return true;
            if (answer == "n") return false;

            Console.WriteLine("Некорректный ввод. Добавки не будут добавлены.");
            return false;
        }
    }


    class HotChocolate : Beverage
    {
        protected override void Brew()
        {
            Console.WriteLine("Растворяем шоколадный порошок в горячей воде");
        }

        protected override void AddCondiments()
        {
            Console.WriteLine("Добавляем взбитые сливки");
        }
    }


    class Program
    {
        static void Main()
        {
            Console.WriteLine("Приготовление чая:");
            Beverage tea = new Tea();
            tea.PrepareRecipe();

            Console.WriteLine("\nПриготовление кофе:");
            Beverage coffee = new Coffee();
            coffee.PrepareRecipe();

            Console.WriteLine("\nПриготовление горячего шоколада:");
            Beverage chocolate = new HotChocolate();
            chocolate.PrepareRecipe();
        }
    }

    //3 посредник 


    interface IMediator
    {
        void SendMessage(string message, User sender);
        void SendPrivateMessage(string message, User sender, string receiverName);
        void AddUser(User user);
        void RemoveUser(User user);
    }


    class ChatRoom : IMediator
    {
        private List<User> users = new List<User>();

        public void AddUser(User user)
        {
            users.Add(user);
            user.SetMediator(this);

            foreach (var u in users)
            {
                if (u != user)
                {
                    u.Receive("[Система] Пользователь " + user.Name + " присоединился к чату");
                }
            }
        }

        public void RemoveUser(User user)
        {
            users.Remove(user);

            foreach (var u in users)
            {
                u.Receive("[Система] Пользователь " + user.Name + " покинул чат");
            }
        }

        public void SendMessage(string message, User sender)
        {
            if (!users.Contains(sender))
            {
                Console.WriteLine("Ошибка: пользователь не состоит в чате");
                return;
            }

            foreach (var user in users)
            {
                if (user != sender)
                {
                    user.Receive(sender.Name + ": " + message);
                }
            }
        }

        public void SendPrivateMessage(string message, User sender, string receiverName)
        {
            if (!users.Contains(sender))
            {
                Console.WriteLine("Ошибка: пользователь не состоит в чате");
                return;
            }

            foreach (var user in users)
            {
                if (user.Name == receiverName)
                {
                    user.Receive("(личное) " + sender.Name + ": " + message);
                    return;
                }
            }

            Console.WriteLine("Пользователь не найден");
        }
    }


    class User
    {
        public string Name { get; private set; }
        private IMediator mediator;

        public User(string name)
        {
            Name = name;
        }

        public void SetMediator(IMediator mediator)
        {
            this.mediator = mediator;
        }

        public void Send(string message)
        {
            mediator.SendMessage(message, this);
        }

        public void SendPrivate(string message, string receiver)
        {
            mediator.SendPrivateMessage(message, this, receiver);
        }

        public void Receive(string message)
        {
            Console.WriteLine(Name + " получил сообщение: " + message);
        }
    }

    // 5. Клиентский код
    class Program
    {
        static void Main()
        {
            ChatRoom chat = new ChatRoom();

            User user1 = new User("Мадина");
            User user2 = new User("Р");
            User user3 = new User("Cергей");

            chat.AddUser(user1);
            chat.AddUser(user2);
            chat.AddUser(user3);

            user1.Send("Всем привет!");
            user2.Send("Привет Мадина");

            user3.SendPrivate("Привет лично", "Мадина");

            chat.RemoveUser(user2);

            user1.Send("Р вышел из чата");
        }
    }
}
