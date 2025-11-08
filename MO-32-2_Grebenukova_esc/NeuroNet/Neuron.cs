using static System.Math;

namespace MO_32_2_Grebenukova_esc.NeuroNet
{
    class Neuron
    {

         // Поля
        private NeuronType type; // тип нейрона
        private double[] weights; // веса
        private double[] inputs; // входы
        private double output; // выход
        private double derivative; // производная

        // константы для функции активации
        // private double a = 0.01d;

        // свойства
        public double[] Weights { get => weights; set => weights = value; }
        public double[] Inputs { get => inputs; set => inputs = value; }
        public double Output { get => output; }
        public double Derivative { get => derivative; }

        // конструктор
        public Neuron(double[] memoryWeights, NeuronType typeNeuron)
        {
            type = typeNeuron;
            weights = memoryWeights;
        }

        // метод активации нейрона 
        public void Activator(double[] i)
        {
            inputs = i; // передача вектора входного сигнала в массив входных данных

            double sum = weights[0]; // аффиное преобразование через смещение(нулевой вес - порог)

            for (int j = 0; j < inputs.Length; j++) // цикл вычисления индуцирования
            {
                sum += inputs[j] * weights[j + 1]; // линейные преобразования входных данных
            }

            switch (type)
            {
                case NeuronType.Hidden:         // для нейронов скрытого слоя
                    output = Logistic(sum);
                    derivative = Logistic_Derivativator(sum);
                    break;

                case NeuronType.Output:         // для нейронов выходного слоя
                    output = Exp(sum);
                    break;
            }
        }

        // функция активации   
        private double Logistic(double sum)
        {
            //double output = (Exp(sum) - Exp(-sum)) / (Exp(sum) + Exp(-sum));

            double output = 1.0 / (1.0 + Exp(-sum));
            return output;
        }
        private double Logistic_Derivativator(double sum)
        {
            //double deriv = 4 * Exp(2 * sum) / Pow((Exp(2 * sum) + 1), 2);

            double deriv = Exp(-sum) / Pow((Exp(-sum) + 1.0), 2);
            return deriv;
        }
    }
}
