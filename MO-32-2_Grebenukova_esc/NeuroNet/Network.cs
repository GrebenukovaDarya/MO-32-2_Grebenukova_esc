
using System;

namespace MO_32_2_Grebenukova_esc.NeuroNet
{
    class Network
    {
        // логистическая функция      15 - 70 - 33 - 10

        // все слои сети
        private InputLayer input_layer = null;
        private HiddenLayer hidden_layer1 = new HiddenLayer(70, 15, NeuronType.Hidden, nameof(hidden_layer1));
        private HiddenLayer hidden_layer2 = new HiddenLayer(33, 70, NeuronType.Hidden, nameof(hidden_layer2));
        private OutputLayer output_layer = new OutputLayer(10, 33, NeuronType.Output, nameof(output_layer));

        private double[] fact = new double[10]; // массив фактического выхода сети
        private double[] e_error_avr; // среднее значение энергии ошибки эпохи обучения

        // свойства
        public double[] Fact { get => fact; } //массив фактического выхода сети
        public double[] E_error_avr { get => e_error_avr; set => e_error_avr = value; } // среднее значение энергии ошибки эпохи обучения

        // конструктор
        public Network() { }

        // прямой проход сети
        public void ForwardPass(Network net, double[] netInput)
        {
            net.hidden_layer1.Data = netInput;
            net.hidden_layer1.Recognize(null, net.hidden_layer2);
            net.hidden_layer2.Recognize(null, net.output_layer);
            net.output_layer.Recognize(net, null);
        }


        public void Train(Network net)
        {
            string pathDirWeights = AppDomain.CurrentDomain.BaseDirectory + "memory\\";

            net.input_layer = new InputLayer(NetworkMode.Train); 
            int epoches = 25;  // эпохи оубчения
            double tmpSumError; // временная переменная суммы ошибок
            double[] errors;  // вектор сигнала ошибки выходного слоя
            double[] temp_gsums1; // вектор градиента 1-го скрытого слоя
            double[] temp_gsums2; // вектор градиента 2-го скрытого слоя

            e_error_avr = new double[epoches];
            for (int k = 0; k < epoches; k++) // перебор эпох обучения
            {
                e_error_avr[k] = 0; // обнуление значения средней энергии ошибки в начале каждой эпохи обучения
                net.input_layer.Shuffling_Array_Rows(net.input_layer.Trainset); // перетасовка
                
                for (int i = 0; i < net.input_layer.Trainset.GetLength(0); i++)
                {
                    double[] tmpTrain = new double[15]; // обучающий образ
                    for (int j = 0; j < tmpTrain.Length; j++)
                    {
                        tmpTrain[j] = net.input_layer.Trainset[i, j + 1];
                    }

                    ForwardPass(net, tmpTrain); // прямой проход обучающего образа

                    // вычисление ошибки по итерации
                    tmpSumError = 0;
                    errors = new double[net.fact.Length];
                    for (int x = 0; x < errors.Length; x++) // цифры от 0 до 9
                    {
                        if (x == net.input_layer.Trainset[i, 0]) 
                            errors[x] = 1.0 - net.fact[x];
                        else
                            errors[x] = -net.fact[x]; // errors[x] = 0.0 -net.fact[x];

                        tmpSumError += errors[x] * errors[x] / 2;
                    }
                    e_error_avr[k] += tmpSumError / errors.Length; //суммарное значение энергии ошибок к-ой эпохи

                    // обратный проход и коррекция весов
                    temp_gsums2 = net.output_layer.BackwardPass(errors);
                    temp_gsums1 = net.hidden_layer2.BackwardPass(temp_gsums2);
                    net.hidden_layer1.BackwardPass(temp_gsums1);
                }
                e_error_avr[k] /= net.input_layer.Trainset.GetLength(0); // среднее значение энергии ошибки одной эпохи


                Console.WriteLine($"Epoch {k}: Error = {e_error_avr[k]}");
                if (double.IsNaN(e_error_avr[k]) || double.IsInfinity(e_error_avr[k]))
                {
                    Console.WriteLine($"NaN detected at epoch {k}. Stopping training.");
                    break;
                }

            }

            net.input_layer = null;

            net.hidden_layer1.WeightsInitialize(MemoryMode.SET, pathDirWeights + nameof(hidden_layer1) + "_memory.csv");
            net.hidden_layer2.WeightsInitialize(MemoryMode.SET, pathDirWeights + nameof(hidden_layer2) + "_memory.csv");
            net.output_layer.WeightsInitialize(MemoryMode.SET, pathDirWeights + nameof(output_layer) + "_memory.csv");

            //net.hidden_layer1.WeightsInitialize(MemoryMode.SET, nameof(hidden_layer1) + "_memory.csv");
            //net.hidden_layer2.WeightsInitialize(MemoryMode.SET, nameof(hidden_layer2) + "_memory.csv");
            //net.output_layer.WeightsInitialize(MemoryMode.SET, nameof(output_layer) + "_memory.csv");
        }



    }
}
