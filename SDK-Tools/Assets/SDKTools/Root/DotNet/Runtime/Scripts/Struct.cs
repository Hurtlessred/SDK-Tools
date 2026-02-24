using System;
using System.Collections;
using System.Collections.Generic;

namespace SDKTools
{
	public readonly struct Unit
	{
		public static readonly Unit Default = new Unit();
	}

    [Serializable]
    public readonly struct Result<T>
    {
        #region Static

        static public Result<T> Invalid { get; } = new Result<T>(false);

        #endregion Static

        public bool IsValid { get; }

        public T Value { get; }

        public Exception Exception { get; }
        public bool HasException => Exception != null;

        private Result(bool validation = false)
        {
            IsValid = validation;
            Value = default;
            Exception = null;
        }

        public Result(T value)
        {
            IsValid = true;
            Value = value;
            Exception = null;
        }

        public Result(Exception e)
        {
            IsValid = false;
            Value = default;
            Exception = e;
        }
    }

    [Serializable]
    public readonly struct Ratio
    {
        #region Static

        static public Ratio Invalid { get; } = new Ratio(false);
        static public Ratio Zero { get; } = new Ratio(0f);
        static public Ratio Min { get; } = new Ratio(-1f);
        static public Ratio Max { get; } = new Ratio(1f);

        #endregion Static

        public bool IsValid { get; }

        public float Value { get; }

        private Ratio(bool validation)
        {
            IsValid = validation;
            Value = 0;
        }

        public Ratio(float value)
        {
            if (value < -1 || value > 1)
            {
                //Debug.LogWarning($"The Ratio value must be between -1 and 1");
            }

            IsValid = true;

            if (value < -1)
            {
                Value = -1;
            }
            else if (value > 1)
            {
                Value = 1;
            }
            else
            {
                Value = value;
            }
        }
    }

    [Serializable]
    public readonly struct URatio
    {
        #region Static

        static public URatio Invalid { get; } = new URatio(false);
        static public URatio Zero { get; } = new URatio(0f);
        static public URatio Min { get; } = new URatio(0f);
        static public URatio Max { get; } = new URatio(1f);

        #endregion Static

        public bool IsValid { get; }

        public float Value { get; }

        private URatio(bool validation)
        {
            IsValid = validation;
            Value = 0;
        }

        public URatio(float value)
        {
            if (value < 0 || value > 1)
            {
                //Debug.LogWarning($"The URatio value must be between 0 and 1");
            }

            IsValid = true;

            if (value < 0)
            {
                Value = 0;
            }
            else if (value > 1)
            {
                Value = 1;
            }
            else
            {
                Value = value;
            }
        }

        public URatio GetScaled(float scale)
        {
            return new URatio(Value * scale);
        }
    }
}