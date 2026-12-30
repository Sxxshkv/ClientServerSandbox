using System;
using System.Collections;
using System.Collections.Generic;
using Services.Clock;

namespace Services.Processes
{
    public class ProcessorDriver : IProcessorDriver
    {
        public int activeEnumeratorsCount => _enumerators.Count;

        readonly IClock _clock;
        readonly List<IEnumerator> _enumerators;
        bool _updating;

        public ProcessorDriver(IClock clock)
        {
            _clock = clock;
            _enumerators = new List<IEnumerator>();

            _clock.onTick.Subscribe(Tick);
        }

        void IProcessorDriver.Execute(IEnumerator enumerator)
        {
            if (enumerator.MoveNext())
            {
                _enumerators.Add(enumerator);
            }
        }

        public List<List<string>> Dump()
        {
            var list = new List<List<string>>();

            foreach (IEnumerator enumerator in _enumerators)
            {
                var enumeratorList = new List<string>();

                switch (enumerator)
                {
                    case Internal.Process process:
                        foreach (IEnumerator processEnumerator in process.enumeratorsStack)
                        {
                            enumeratorList.Add(processEnumerator.ToString());
                        }

                        break;

                    default:
                        enumeratorList.Add(enumerator.ToString());
                        break;
                }

                list.Add(enumeratorList);
            }

            return list;
        }

        void Tick()
        {
            if (_updating)
            {
                throw new Exception("Recursive processor driver update");
            }

            try
            {
                _updating = true;

                UpdateInternal();
            }
            finally
            {
                _updating = false;
            }
        }

        void UpdateInternal()
        {
            int startCount = _enumerators.Count;
            int index = 0;

            for (int i = 0; i < startCount; i++)
            {
                IEnumerator e = _enumerators[index];

                if (!e.MoveNext())
                {
                    _enumerators.RemoveAt(index);
                }
                else
                {
                    index++;
                }
            }
        }
    }
}
