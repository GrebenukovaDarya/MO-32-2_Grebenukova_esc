using System;
using System.IO;
//using System.Security.Cryptography;
using System.Windows.Forms;

namespace MO_32_2_Grebenukova_esc.NeuroNet
{
    abstract class Layer
    {
        // fields
        protected string name_Layer;
        string pathDirWeights;
        string pathFileWeights;
        protected int numofneurons;
        protected int numofprevneurons;
        protected const double learningrate = 0.35; // 0.1 // 0.4
        protected const double momentum = 0.00d; //0.050d;
        protected double[,] lastdeltaweights;
        protected double[,] tempWeights;
        protected Neuron[] neurons;
        //double[,] Weights;


        // Свойства
        public Neuron[] Neurons { get => neurons; set => neurons = value; }
        public double[] Data
        {
            set
            {
                for(int i = 0; i < numofneurons; i++)
                {
                    Neurons[i].Activator(value);
                }
            }
        }

        // Конструктор
        protected Layer(int non, int nopn, NeuronType nt, string nm_Layer)
        {
            
            numofneurons = non;
            numofprevneurons = nopn;
            Neurons = new Neuron[non];
            name_Layer = nm_Layer;
            pathDirWeights = AppDomain.CurrentDomain.BaseDirectory + "memory\\";
            pathFileWeights = pathDirWeights + name_Layer + "_memory.csv";
            lastdeltaweights = new double[non, nopn + 1];
            
            double[,] Weights;

            if (File.Exists(pathFileWeights))
            {
                Weights = WeightsInitialize(MemoryMode.INIT, pathFileWeights);
                // Weights = WeightsInitialize(MemoryMode.GET, pathFileWeights);
            }
            else
            {
                Directory.CreateDirectory(pathDirWeights);
                Weights = WeightsInitialize(MemoryMode.INIT, pathFileWeights);
            }

            //цикл формиррования нейрона слоя
            for (int i = 0; i < non; i++)
            {
                double[] tmp_weights = new double[nopn + 1];
                for(int j = 0; j < nopn + 1; j++)
                {
                    tmp_weights[j] = Weights[i, j];
                }
                Neurons[i] = new Neuron(tmp_weights, nt); //заполнение массива нейронами
            }

           // WeightsInitialize(MemoryMode.SET, pathFileWeights);
        }

        public double[,] WeightsInitialize(MemoryMode mm, string path)
        {
            double[,] weights = new double[numofneurons, numofprevneurons + 1];

            switch (mm)
            {
                case MemoryMode.GET:
                    // считывание
                    char[] delim = new char[] { ';', ' ' };
                    string[] tmpStrWeights = File.ReadAllLines(path);
                    string[] memory_element;
                    for(int i = 0; i < numofneurons; i++)
                    {
                        memory_element = tmpStrWeights[i].Split(delim);
                        for (int j = 0; j < numofprevneurons + 1; j++)
                        {
                            weights[i, j] = double.Parse(memory_element[j].Replace(',', '.'), System.Globalization.CultureInfo.InvariantCulture);
                        }
                    }
                    break;

                case MemoryMode.SET:
                   // string setPath = AppDomain.CurrentDomain.BaseDirectory + "weights.txt";
                    string Str ="";
                    for (int i = 0; i < numofneurons; i++)
                    {
                        Str += Neurons[i].Weights[0].ToString();
                        for (int j = 1; j < numofprevneurons + 1; j++)
                        {
                            Str += ";" + Neurons[i].Weights[j].ToString();
                        }
                        Str += "\n";
                    }
                    File.WriteAllText(path, Str);
                    break;

                case MemoryMode.INIT:
                    weights = WeightsGeneration(numofneurons, numofprevneurons + 1);
                    WeightsTuning(ref weights, numofneurons, numofprevneurons + 1);
                    break;
            }

            return weights;
        }

        private double[,] WeightsGeneration (int l, int c)
        {
            double[,] weights = new double[l, c];
            Random random = new Random();
            for (int i = 0; i < l; i++)
            {
                for (int j = 0; j < c; j++)
                {
                    weights[i, j] = random.NextDouble();
                    // weights[i, j] = random.NextDouble() * 2 - 1;
                }
            }
            return weights;
        }
        //private void WeightsTuning (ref double[,] weights, int l, int c)
        //{
        //    double [,] newWeigths = weights;
        //    for (int i = 0; i < l; i++)
        //    {
        //        double am = 0;
        //        for (int j = 0; j < c; j++)
        //        {
        //            am += weights[i, j];
        //            // am += Math.Abs(weights[i, j]);
        //        }
        //        am /= (double)c;

        //        double s = 0;
        //        for (int j = 0; j < c; j++)
        //        {
        //            weights[i, j] -= am;

        //            // s += Math.Abs(weights[i, j]);
        //            s += weights[i, j];
        //        }
        //        s /= (double)c;

        //        double dev = 0;
        //        for (int j = 0; j < c; j++)
        //        {
        //            dev += Math.Pow(weights[i, j] - s, 2);
        //        }
        //        dev /= (double)c;
        //        for (int j = 0; j < c; j++)
        //        {
        //            weights[i, j] = newWeigths[i, j] / Math.Sqrt(dev);
        //        }
        //    }
        //}

        private void WeightsTuning(ref double[,] weights, int l, int c)
        {
            for (int i = 0; i < l; i++)
            {

                // среднее арифметическое каждой строки
                double am = 0;
                for (int j = 0; j < c; j++)
                {
                    am += weights[i, j];
                }
                am /= (double)c;

                // вычитаем из каждого числа ср арифметическое
                // ищем квадратическое отклонение
                double dev = 0;
                for (int j = 0; j < c; j++)
                {
                    weights[i, j] -= am;
                    dev += Math.Pow(weights[i, j], 2);
                }
                dev /= (double)c;

                // делим на ср кв
                double s = Math.Sqrt(dev);
                for (int j = 0; j < c; j++)
                {
                    weights[i, j] = weights[i, j]/s;
                }

                //for(int j = 0; j < c; j++)
                //{
                //    weights[i, j] = Math.Max(-1, Math.Min(1, weights[i, j]));
                //}
                
            }
        }

       abstract public void Recognize(Network net, Layer nextLayer); //для прямых проходов

       abstract public double[] BackwardPass(double[] stuff); //для обратных
    }
}
