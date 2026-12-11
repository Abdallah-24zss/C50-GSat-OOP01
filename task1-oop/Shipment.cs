using System;
using System.Collections.Generic;
using System.Text;
using static task1_oop.Program;

namespace task1_oop
{

    public struct DeliveryAddress
    {
        public string City;
        public string Street;
        public int BuildingNumber;

        public DeliveryAddress(string city, string street, int buildingNumber)
        {
            City = city;
            Street = street;
            BuildingNumber = buildingNumber;
        }

        public string GetFullAddress()
        {
            return $"{BuildingNumber} {Street}, {City}";
        }
    }


    #region Q2(practical)

    // Create a Shipment struct with private fields:
    // TrackingCode, Description, Weight, and DeliveryFee

    // Apply proper encapsulation using public properties:
    // TrackingCode cannot be null, empty, or whitespace.
    // Description cannot be null, empty, or whitespace.
    // Weight must be greater than 0.
    // DeliveryFee must be greater than 0.
    // If an invalid value is assigned, keep the previous valid value.

    // Add the following properties:
    // - TrackingCode: read-only from outside the struct.
    // - Description: read/write with validation.
    // - Weight: read/write with validation.
    // - DeliveryFee: public getter and private setter.
    // - Destination: public read/write property.
    // - EstimatedCost: calculated property that returns
    //   DeliveryFee + (Weight * 5).
    // - EstimatedCost must not be stored in a separate field.


    // Solution
    public struct Shipment
    {
        private string trackingCode;
        private string description;
        private double weight;
        private decimal deliveryFee;

        public string TrackingCode
        {
            get
            {
                return trackingCode;
            }

            private set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    trackingCode = value;
            }
        }

        public string Description
        {
            get
            {
                return description;
            }

            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    description = value;
            }
        }

        public double Weight
        {
            get
            {
                return weight;
            }

            set
            {
                if (value > 0)
                    weight = value;
            }
        }

        public decimal DeliveryFee
        {
            get
            {
                return deliveryFee;
            }

            private set
            {
                if (value > 0)
                    deliveryFee = value;
            }
        }

        public DeliveryAddress Destination { get; set; }

        public decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + (decimal)(Weight * 5);
            }
        }
    }

    #endregion
}
