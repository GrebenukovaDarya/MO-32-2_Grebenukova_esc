using System;
using System.IO;

namespace MO_32_2_Grebenukova_esc.NeuroNet
{
    class InputLayer
    {
        // поля
        private double[,] trainset; // 100 изображений в обучающей выборке
        private double[,] testset; // 10 изображений в тестовой выборке

        // свойства
        public double[,] Trainset { get => trainset; }
        public double[,] Testset { get => testset; }

        // конструктор
        public InputLayer(NetworkMode nm)
        {
            string path = AppDomain.CurrentDomain.BaseDirectory; // директория
            string[] tmpArrStr; // временный массив строк
            string[] tmpStr; // временный (вспомогательный) массив элементов в строке

            switch (nm)
            {
                case NetworkMode.Train:
                    tmpArrStr = File.ReadAllLines(path + "train.txt"); // Считываем из файла
                    trainset = new double[tmpArrStr.Length, 16]; // Определение массива обучения

                    for (int i = 0; i < tmpArrStr.Length; i++) // Цикл перебора строк обучающей выборки
                    {
                        tmpStr = tmpArrStr[i].Split(' '); // Разбиение i-той строки на массив отдельных элементов

                        for (int j = 0; j < 16; j++) // Цикл заполнения i-той строки обучающей выборки
                        {
                            trainset[i, j] = double.Parse(tmpStr[j]);
                        }
                    }

                    Shuffling_Array_Rows(trainset); // Перетасовка обучающей выборки (метод Фишера-Йетса)
                    break;

                case NetworkMode.Test:
                    tmpArrStr = File.ReadAllLines(path + "test.txt"); // Считываем из файла
                    testset = new double[tmpArrStr.Length, 16]; // Определение массива тестов

                    for (int i = 0; i < tmpArrStr.Length; i++) // Цикл перебора строк тестовой выборки
                    {
                        tmpStr = tmpArrStr[i].Split(' '); // Разбиение i-той строки на массив отдельных элементов

                        for (int j = 0; j < 16; j++) // Цикл заполнения i-той строки тестовой выборки
                        {
                            testset[i, j] = double.Parse(tmpStr[j]);
                        }
                    }

                    Shuffling_Array_Rows(testset); // Перетасовка тестовой выборки (метод Фишера-Йетса)
                    break;
            }
        }

        public void Shuffling_Array_Rows(double[,] arr)
        {
            Random random = new Random();
            for (int i = arr.GetLength(0) - 1; i > 0; i--)
            {
                int n = random.Next(i + 1);

                for(int j = 0; j < arr.GetLength(1); j++)
                {
                    double tmp = arr[i, j];
                    arr[i, j] = arr[n, j];
                    arr[n, j] = tmp;
                }
            }
        }

    }
}
