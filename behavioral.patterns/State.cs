using System;

namespace StateDemo
{
    public interface IDoorState
    {
        void Open(Door door);
        void Close(Door door);
        void Lock(Door door);
        void Unlock(Door door);
        string Name { get; }
    }

    public class Door
    {
        public IDoorState State { get; private set; }

        public Door()
        {
            State = new ClosedState();
        }

        public void SetState(IDoorState state) => State = state;

        public void Open() => State.Open(this);
        public void Close() => State.Close(this);
        public void Lock() => State.Lock(this);
        public void Unlock() => State.Unlock(this);
    }

    public class ClosedState : IDoorState
    {
        public string Name => "Closed";

        public void Open(Door door)
        {
            Console.WriteLine("Door opened.");
            door.SetState(new OpenState());
        }

        public void Close(Door door) => Console.WriteLine("Door is already closed.");

        public void Lock(Door door)
        {
            Console.WriteLine("Door locked.");
            door.SetState(new LockedState());
        }

        public void Unlock(Door door) => Console.WriteLine("Door is not locked.");
    }

    public class OpenState : IDoorState
    {
        public string Name => "Open";

        public void Open(Door door) => Console.WriteLine("Door is already open.");

        public void Close(Door door)
        {
            Console.WriteLine("Door closed.");
            door.SetState(new ClosedState());
        }

        public void Lock(Door door) => Console.WriteLine("Can't lock an open door. Close it first.");
        public void Unlock(Door door) => Console.WriteLine("Door is not locked.");
    }

    public class LockedState : IDoorState
    {
        public string Name => "Locked";

        public void Open(Door door) => Console.WriteLine("Can't open. Door is locked.");
        public void Close(Door door) => Console.WriteLine("Door is locked and closed.");

        public void Lock(Door door) => Console.WriteLine("Door is already locked.");

        public void Unlock(Door door)
        {
            Console.WriteLine("Door unlocked.");
            door.SetState(new ClosedState());
        }
    }

    internal class Program
    {
        static void Main()
        {
            var door = new Door();
            Console.WriteLine("State: " + door.State.Name);

            door.Open();
            Console.WriteLine("State: " + door.State.Name);

            door.Lock();
            door.Close();
            Console.WriteLine("State: " + door.State.Name);

            door.Lock();
            Console.WriteLine("State: " + door.State.Name);

            door.Open();
            door.Unlock();
            door.Open();
        }
    }
}

