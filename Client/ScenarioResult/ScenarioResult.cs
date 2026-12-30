using System;

namespace Scenarios.Result
{
    public class ScenarioResult<T>
    {
        public bool hasResult => _isResultSet;

        T _result;
        bool _isResultSet;

        public T GetValue()
        {
            if (!_isResultSet)
            {
                throw new Exception("Scenario result not set");
            }

            return _result;
        }

        public void SetResult(T result)
        {
            if (_isResultSet)
            {
                throw new Exception("Scenario result already set");
            }

            _isResultSet = true;
            _result = result;
        }
    }
}
