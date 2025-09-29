using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tugas_DatStruct_W3_JevonValentino_160424066
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //--------array---------

            int[] arr = new int[5];
            int count = 0;

            // Insert
            arr[count++] = 10;
            arr[count++] = 20;
            arr[count++] = 30;

            // Traverse + Print
            Console.Write("Array: ");
            for (int i = 0; i < count; i++)
                Console.Write(arr[i] + " ");
            Console.WriteLine();

            //search
            Console.Write("Search Data : ");
            int search = int.Parse(Console.ReadLine());

            for (int i = 0; i < count; i++)
            {
                if (arr[i] == search)
                {
                    Console.WriteLine(search + " ditemukan di indeks " + i);
                }
            }
            
            //delete
            Console.Write("Pilih indeks : ");
            int index = int.Parse(Console.ReadLine());

            for (int i = index; i < count - 1; i++)
                arr[i] = arr[i + 1];
            count--;

            // Print setelah hapus
            Console.Write("Array setelah hapus: ");
            for (int i = 0; i < count; i++)
                Console.Write(arr[i] + " ");
            Console.WriteLine("\n");

            //----list----
            List<int> list = new List<int>();

            //insert
            list.Add(10);
            list.Add(20);
            list.Add(30);

            //transverse + print
            Console.Write("List : ");
            foreach(int i in list)
            {
                Console.Write(i + " ");
            }
            Console.WriteLine();

            //search
            Console.Write("Search data : ");
            int searchList = int.Parse(Console.ReadLine());
            bool ketemu = false;
            for (int i = 0; i < list.Count; i++)
            {
                if (list[i] == searchList)
                {
                    Console.WriteLine(list[i] + " ditemukan di indeks " + i);
                    ketemu = true;
                }
            }

            if (ketemu == false)
            {
                Console.WriteLine("Data tidak ditemukan");
            }

            //delete
            Console.Write("Delete data : ");
            int delete = int.Parse(Console.ReadLine());
            list.Remove(delete);
            foreach (int i in list)
            {
                Console.Write(i + " ");
            }
            Console.WriteLine();


            //arraylist
            Console.WriteLine("---ArrayList-----");
            ArrayList arrList = new ArrayList();

            // Insert
            arrList.Add(10);
            arrList.Add(20);
            arrList.Add(30);

            // Traverse + Print
            Console.Write("ArrayList: ");
            foreach (int i in arrList)
                Console.Write(i + " ");
            Console.WriteLine();

            //search
            Console.Write("Search data : ");
            int searchArrlist = int.Parse(Console.ReadLine());
            for (int i = 0; i < arrList.Count; i++)
            {
                if ((int)arrList[i] == searchArrlist)
                {
                    Console.WriteLine(arrList[i] + " ditemukan di indeks " + i);
                }
            }

            //delete 
            Console.WriteLine("Delete data : ");
            int deleteArrlist = int.Parse(Console.ReadLine());
            arrList.Remove(deleteArrlist);
            Console.Write("ArrayList: ");
            foreach (int i in arrList)
                Console.Write(i + " ");
            Console.WriteLine();

            //----queue------
            Console.WriteLine("=== QUEUE ===");
            Queue<int> queue = new Queue<int>();

            // Insert (Enqueue)
            queue.Enqueue(10);
            queue.Enqueue(20);
            queue.Enqueue(30);

            // Traverse + Print
            Console.Write("Queue: ");
            foreach (int i in queue)
                Console.Write(i + " ");
            Console.WriteLine();

            // Search
            Console.Write("Search data : ");
            int deleteQue = int.Parse(Console.ReadLine());
            Console.WriteLine(queue.Contains(deleteQue) ? $"Ditemukan {deleteQue}" : "Tidak ditemukan");

            // Delete
            queue.Dequeue();

            // Print setelah hapus
            Console.Write("Queue setelah hapus: ");
            foreach (var item in queue)
                Console.Write(item + " ");
            Console.WriteLine("\n");
        }
    }
}
