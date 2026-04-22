using System;

namespace ASD.lab1
{
    
    // 1
    public class ArrayStack
    {
        private int[] _array;
        private int _top;
        private int _capacity;

        public ArrayStack(int capacity = 10)
        {
            _capacity = capacity;
            _array = new int[_capacity];
            _top = -1; // empty stack
        }

        public void Push(int item)
        {
            if (_top == _capacity - 1)
            {
                _capacity *= 2;
                Array.Resize(ref _array, _capacity);
            }
            _array[++_top] = item;
        }

        public int Pop()
        {
            if (IsEmpty()) throw new InvalidOperationException("error: stack empty");
            return _array[_top--];
        }

        public bool IsEmpty() => _top == -1;

        public void Print()
        {
            Console.Write("stack content: ");
            if (IsEmpty())
            {
                Console.WriteLine("empty.");
                return;
            }
            for (int i = _top; i >= 0; i--)
            {
                Console.Write(_array[i] + " ");
            }
            Console.WriteLine();
        }
    }
    // 2
    public class DoublyLinkedList
    {
        public class Node
        {
            public string Data;
            public Node Prev;
            public Node Next;

            public Node(string data)
            {
                Data = data;
            }
        }

        private Node _head;
        private Node _tail;

        public void AddFirst(string data)
        {
            Node newNode = new Node(data);
            if (_head == null)
            {
                _head = _tail = newNode;
            }
            else
            {
                newNode.Next = _head;
                _head.Prev = newNode;
                _head = newNode;
            }
        }

        public void AddLast(string data)
        {
            Node newNode = new Node(data);
            if (_tail == null)
            {
                _head = _tail = newNode;
            }
            else
            {
                _tail.Next = newNode;
                newNode.Prev = _tail;
                _tail = newNode;
            }
        }

        public void Remove(string data)
        {
            Node current = _head;
            while (current != null)
            {
                if (current.Data == data)
                {
                    if (current.Prev != null) current.Prev.Next = current.Next;
                    else _head = current.Next;

                    if (current.Next != null) current.Next.Prev = current.Prev;
                    else _tail = current.Prev;

                    return;
                }
                current = current.Next;
            }
        }

        public void Print()
        {
            Console.Write("stack content: ");
            if (_head == null)
            {
                Console.WriteLine("empty.");
                return;
            }
            Node current = _head;
            while (current != null)
            {
                Console.Write($"[{current.Data}] <-> ");
                current = current.Next;
            }
            Console.WriteLine("null");
        }
    }

    // main
    class Program
    {
        static void Main(string[] args)
        {
            // test 1
            Console.WriteLine("task 1 (stack)");
            ArrayStack stack1 = new ArrayStack();
            stack1.Push(10);
            stack1.Push(25);
            stack1.Push(30);
            stack1.Push(45);
            stack1.Print();

            Console.WriteLine("-> delete 2 elements...");
            stack1.Pop();
            stack1.Pop();
            stack1.Print();
            Console.WriteLine();


            // test 2
            Console.WriteLine("task 2(doublylinkedlist)");
            DoublyLinkedList list2 = new DoublyLinkedList();
            list2.AddLast("A");  // 10 in 16
            list2.AddLast("1F"); // 31 in 16
            list2.AddFirst("B"); // 11 in 16
            list2.Print();

            Console.WriteLine("-> delete '1F'...");
            list2.Remove("1F");
            list2.Print();
            Console.WriteLine();


            //test 3
            Console.WriteLine("task 3");
            ArrayStack stack3 = new ArrayStack();
            DoublyLinkedList list3 = new DoublyLinkedList();

            int[] elementsToAdd = { -15, 42, -8, 0, 255, -128 };
            foreach (var el in elementsToAdd)
            {
                stack3.Push(el);
            }

            Console.WriteLine("start:");
            Console.Write("1. stack: "); stack3.Print();
            Console.Write("2. list: "); list3.Print();

            Console.WriteLine("\n-> ...");
            while (!stack3.IsEmpty())
            {
                int val = stack3.Pop();

                if (val >= 0)
                {
                    list3.AddFirst(val.ToString("X"));
                }
                else
                {
                    int invertedVal = Math.Abs(val);
                    list3.AddLast(invertedVal.ToString("X"));
                }
            }

            Console.WriteLine("\nfinish:");
            Console.Write("1. stack: "); stack3.Print();
            Console.Write("2. list: "); list3.Print();

            Console.ReadLine();
        }
    }
}