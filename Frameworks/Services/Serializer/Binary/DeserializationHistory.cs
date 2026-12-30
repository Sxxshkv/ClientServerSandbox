using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace Services.Serializer.Binary
{
    class DeserializationHistory
    {
        const int QueueSize = 30;

        public string[] messages => _messagesQueue.ToArray();

        readonly Queue<string> _messagesQueue = new Queue<string>();

        public void LogNull()
        {
            AddMessage("null");
        }

        public void LogType(Type type)
        {
            AddMessage($"type read: {FormatTypeName(type)}");
        }

        public void LogArrayCount(int count)
        {
            AddMessage($"array of {count} elements");
        }

        public void LogField(FieldInfo field)
        {
            AddMessage($"field '{field.Name}' of type {FormatTypeName(field.FieldType)}");
        }

        string FormatTypeName(Type type)
        {
            var resultBuilder = new StringBuilder($"{type.Namespace}.{type.Name}");

            if (type.IsGenericType)
            {
                Type[] genericArguments = type.GetGenericArguments();

                resultBuilder.Append('(');

                foreach (Type genericArgument in genericArguments)
                {
                    resultBuilder.Append(FormatTypeName(genericArgument));
                    resultBuilder.Append(", ");
                }

                resultBuilder.Remove(resultBuilder.Length - 2, length: 2);
                resultBuilder.Append(')');
            }

            return resultBuilder.ToString();
        }

        void AddMessage(string message)
        {
            _messagesQueue.Enqueue(message);

            if (_messagesQueue.Count > QueueSize)
            {
                _messagesQueue.Dequeue();
            }
        }
    }
}
