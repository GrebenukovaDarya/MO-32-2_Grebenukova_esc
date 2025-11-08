namespace MO_32_2_Grebenukova_esc.NeuroNet
{
    enum MemoryMode    // режим работы памяти
    {
        GET,    // считывание памяти
        SET,    // сохранение памяти
        INIT    // инициализация
    }
    enum NeuronType     // тип нейрона
    {
        Hidden,    // скрытый
        Output    // выходной
    }
    enum NetworkMode    // режим работы сети
    {
        Train,    // обучение
        Test,    // проверка
        Demo     // распознавание
    }
}
