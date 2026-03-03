using System.Collections.Generic;
using UnityEngine;

public class InputBuffer
{
    private struct BufferedInput
    {
        public string actionName;
        public float timestamp;
    }

    private Queue<BufferedInput> buffer = new Queue<BufferedInput>(); // Cola de entradas [9]
    private float bufferTime = 0.35f; // Ventana de 1.25 seg para recordar el input [9]

    public void AddInput(string action)
    {
        buffer.Enqueue(new BufferedInput { actionName = action, timestamp = Time.time });
    }

    public string ConsumeInput()
    {
        while (buffer.Count > 0)
        {
            var input = buffer.Dequeue();
            if (Time.time - input.timestamp <= bufferTime) // Aún es válido [9]
                return input.actionName;
        }
        return null;
    }
    public string PeekInput()
    {
        while (buffer.Count > 0)
        {
            var input = buffer.Peek(); // 👈 NO lo elimina

            if (Time.time - input.timestamp <= bufferTime)
                return input.actionName;

            buffer.Dequeue(); // si expiró, recién aquí lo borramos
        }

        return null;
    }
}