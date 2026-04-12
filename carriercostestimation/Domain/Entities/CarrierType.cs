using System;

namespace carriercostestimation.Domain.Entities
{
    public sealed class CarrierType
    {
        public static CarrierType Standard = new CarrierType("standard");
        public static CarrierType Express = new CarrierType("express");

        public string Name { get; private set; }

        private CarrierType(string name)
        {
            if (name == null)
            {
                throw new ArgumentNullException("name");
            }

            Name = name;
        }

        public static CarrierType FromString(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Carrier type is required.", "name");
            }

            string normalized = name.Trim().ToLower();
            switch (normalized)
            {
                case "standard":
                    return Standard;
                case "express":
                    return Express;
                default:
                    throw new ArgumentException("Unknown carrier type", "name");
            }
        }

        public override string ToString()
        {
            return Name;
        }
    }
}
