using System;

namespace Indexers
{
    public struct MyVector
    {
        public float X { get; set; }
        public float Y { get; set; }

        public float this[int i]
        {
            get => i switch
            {
                0 => X,
                1 => Y,
                _ => throw new IndexOutOfRangeException(),
            };

            set
            {
                if (i == 0) X = value;
                else if (i == 1) Y = value;
                else throw new IndexOutOfRangeException();
            }
        }

        public float this[string s]
        {
            get => s.ToLower() switch
            {
                "x" or "a" or "0" => X,
                "y" or "b" or "1" => Y,
                _ => throw new IndexOutOfRangeException(),
            };

            set
            {
                s = s.ToLower();
                if (s == "x" || s == "a" || s == "0") X = value;
                else if (s == "y" || s == "b" || s == "1") Y = value;
                else throw new IndexOutOfRangeException();
            }
        }

        public MyVector(float x, float y)
        {
            X = x;
            Y = y;
        }
    }
}