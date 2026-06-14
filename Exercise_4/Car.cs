using System;
using System.Collections.Generic;
using System.Text;

namespace Exercise_4
{
    public class Car
    {
        private string ownerId;
        private string carId;
        private string engineNumber;
        private string chassisNumber;
        private string brand;
        private double price;
        private int year;

        public string OwnerId { get { return ownerId; } set { ownerId = value; } }
        public string CarId { get { return carId; } set { carId = value; } }
        public string EngineNumber { get { return engineNumber; } set { engineNumber = value; } }
        public string ChassisNumber { get { return chassisNumber; } set { chassisNumber = value; } }
        public string Brand { get { return brand; } set { brand = value; } }
        public double Price { get { return price; } set { price = value; } }
        public int Year { get { return year; } set { year = value; } }
    }
}
