using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Autobase
{
    public class Car
    {
        public string Model { get; set; }
        public bool IsFunctional { get; set; }
        public int Capacity { get; set; }

        public Car(string model, int capacity)
        {
            Model = model;
            Capacity = capacity;
            IsFunctional = true;
        }
    }
}

