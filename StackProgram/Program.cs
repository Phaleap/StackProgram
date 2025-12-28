using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StackProgram
{
    internal class Program
    {
        static void Main()
        {
            int size = 5;
            int[] stack = new int[size];
            int top = -1;
            int choice;

            do
            {
                Console.WriteLine("\n--- STACK MENU ---");
                Console.WriteLine("1. Push");
                Console.WriteLine("2. Pop");
                Console.WriteLine("3. Is Empty");
                Console.WriteLine("4. Is Full");
                Console.WriteLine("5. Display");
                Console.WriteLine("6. Exit");
                Console.Write("Enter your choice: ");
                choice = int.Parse(Console.ReadLine());

                switch (choice)
                {
                    case 1: 
                        if (top == size - 1)
                        {
                            Console.WriteLine("Stack is Full!");
                        }
                        else
                        {
                            Console.Write("Enter value to push: ");
                            int value = int.Parse(Console.ReadLine());
                            top++;
                            stack[top] = value;
                            Console.WriteLine("Value pushed successfully.");
                        }
                        break;

                    case 2: 
                        if (top == -1)
                        {
                            Console.WriteLine("Stack is Empty!");
                        }
                        else
                        {
                            Console.WriteLine("Popped value: " + stack[top]);
                            top--;
                        }
                        break;

                    case 3:
                        Console.WriteLine(top == -1 ? "Stack is Empty" : "Stack is NOT Empty");
                        break;

                    case 4: 
                        Console.WriteLine(top == size - 1 ? "Stack is Full" : "Stack is NOT Full");
                        break;

                    case 5: 
                        if (top == -1)
                        {
                            Console.WriteLine("Stack is Empty!");
                        }
                        else
                        {
                            Console.WriteLine("Stack elements:");
                            for (int i = top; i >= 0; i--)
                            {
                                Console.WriteLine(stack[i]);
                            }
                        }
                        break;
                }

            } while (choice != 6);
        }
    }
}
