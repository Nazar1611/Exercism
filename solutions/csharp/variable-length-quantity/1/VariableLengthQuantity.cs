using System;
using System.Collections.Generic;

public static class VariableLengthQuantity
{
    public static uint[] Encode(uint[] numbers)
    {
        var result = new List<uint>();
        var buffer = new Stack<uint>();

        foreach (uint number in numbers)
        {
            uint value = number;

            // наймолодші 7 бітів іде останнім байтом, без біта продовження
            buffer.Push(value & 0x7F);
            value >>= 7;

            // решта груп отримують встановлений старший біт
            while (value > 0)
            {
                buffer.Push((value & 0x7F) | 0x80);
                value >>= 7;
            }

            // стек віддає байти від старших груп до молодших
            while (buffer.Count > 0)
                result.Add(buffer.Pop());
        }

        return result.ToArray();
    }

    public static uint[] Decode(uint[] bytes)
    {
        var result = new List<uint>();
        uint current = 0;
        bool inProgress = false;

        foreach (uint b in bytes)
        {
            if ((current >> 25) != 0)
                throw new OverflowException("Значення не вміщується у 32 біти.");

            current = (current << 7) | (b & 0x7F);
            inProgress = true;

            if ((b & 0x80) == 0)
            {
                result.Add(current);
                current = 0;
                inProgress = false;
            }
        }

        if (inProgress)
            throw new InvalidOperationException("Неповна послідовність байтів.");

        return result.ToArray();
    }
}