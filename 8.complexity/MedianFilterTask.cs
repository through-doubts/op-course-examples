using System;
using System.Collections.Generic;

namespace Recognizer;

internal static class MedianFilterTask
{
    public static double[,] MedianFilter(double[,] original)
    {
        var d0 = original.GetLength(0);
        var d1 = original.GetLength(1);
        var result = new double[d0, d1];
        // Указываем capacity у списка
        var values = new List<double>(9);
        for (var x = 0; x < d0; x++)
        for (var y = 0; y < d1; y++)
        {
            result[x, y] = ApplyMedianFilter(original, values, x, y);
            // Переиспользуем один экземпляр списка на каждой итерации цикла
            values.Clear();
        }
        return result;
    }

    private static double ApplyMedianFilter(double[,] image, List<double> values, int x, int y)
    {
        // Вычислим заранее left, right, top, bottom, 
        // чтобы в каждой итерации цикла не проверять,
        // попадает ли точка внутрь изображения

        #region Calculate

        var left = 0;
        var right = 0;
        var top = 0;
        var bottom = 0;

        #endregion

        for (var x1 = left; x1 <= right; x1++)
        for (var y1 = top; y1 <= bottom; y1++)
            values.Add(image[x1, y1]);
        values.Sort();
        return Median(values);
    }

    #region Median

    public static double Median(List<double> sortedValues)
    {
        throw new NotImplementedException();
    }

    #endregion
}
