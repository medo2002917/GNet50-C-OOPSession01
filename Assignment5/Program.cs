using System;

namespace Assignment5
{
    #region Part 01 - Theoretical Questions

    /*
    Question 1:

    A) What happens when a DeliveryAddress variable is
       copied into another variable and the copy is modified?

    Answer:
    DeliveryAddress is a struct (Value Type).
    When a struct is copied, a copy of its data is created.
    Modifying the copied variable does not affect
    the original variable.


    B) What happens when a Customer variable is copied
       into another variable and one variable modifies
       the object?

    Answer:
    Customer is a class (Reference Type).
    When a reference type is copied, only the reference
    is copied, not the object itself.
    Both variables refer to the same object.
    Modifying the object through one variable affects
    the other variable.
    */

    /*
    Question 2:

    A) Identify at least three problems with this design
       from an encapsulation perspective.

    Answer:
    1. All fields are public and can be modified directly.
    2. Description can be null, empty, or whitespace.
    3. Weight can be zero or negative.
    4. DeliveryFee can be zero or negative.
    5. There is no validation to protect the data.


    B) How can private fields and public properties
       improve this design?

    Answer:
    Private fields prevent direct access to internal data.

    Public properties provide controlled access to
    private fields using getters and setters.

    Validation inside setters prevents invalid values
    and keeps the previous valid values.

    This improves encapsulation and protects the data.
    */

    #endregion


    #region Part 02 - Practical

    #region Question 1 - DeliveryAddress Struct

    public struct DeliveryAddress
    {
        #region Fields

        public string City;
        public string Street;
        public int BuildingNumber;

        #endregion

        #region Constructor

        public DeliveryAddress(string city,
                               string street,
                               int buildingNumber)
        {
            City = city;
            Street = street;
            BuildingNumber = buildingNumber;
        }

        #endregion

        #region Methods

        public string GetFullAddress()
        {
            return $"{BuildingNumber} {Street}, {City}";
        }

        #endregion
    }

    #endregion


    #region Question 2 - Shipment Struct

    public struct Shipment
    {
        #region Fields

        private string _trackingCode;
        private string _description;
        private double _weight;
        private decimal _deliveryFee;

        #endregion

        #region Properties

        // Read-Only Property
        public string TrackingCode
        {
            get
            {
                return _trackingCode;
            }
        }

        // Read/Write Property
        public string Description
        {
            get
            {
                return _description;
            }

            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    _description = value;
                }
            }
        }

        // Read/Write Property
        public double Weight
        {
            get
            {
                return _weight;
            }

            set
            {
                if (value > 0 && !double.IsInfinity(value))
                {
                    _weight = value;
                }
            }
        }

        // Property with Private Setter
        public decimal DeliveryFee
        {
            get
            {
                return _deliveryFee;
            }

            private set
            {
                if (value > 0)
                {
                    _deliveryFee = value;
                }
            }
        }

        // Auto-Implemented Property
        public DeliveryAddress Destination { get; set; }

        // Computed Property
        public decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + ((decimal)Weight * 5);
            }
        }

        #endregion


        #region Constructor Overloading

        // First Constructor
        public Shipment(string trackingCode)
            : this(trackingCode,
                   "Unknown",
                   1,
                   50,
                   new DeliveryAddress("Unknown", "Unknown", 0))
        {
        }

        // Second Constructor
        public Shipment(string trackingCode,
                        string description,
                        double weight,
                        decimal deliveryFee,
                        DeliveryAddress destination)
        {
            // Default values
            _trackingCode = "Unknown";
            _description = "Unknown";
            _weight = 1;
            _deliveryFee = 50;

            Destination = destination;

            // TrackingCode Validation
            if (!string.IsNullOrWhiteSpace(trackingCode))
            {
                _trackingCode = trackingCode;
            }

            // Properties Validation
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
        }

        #endregion


        #region Methods

        public void UpdateDeliveryFee(decimal newFee)
        {
            DeliveryFee = newFee;
        }

        public void PrintShipment()
        {
            Console.WriteLine($"Tracking Code: {TrackingCode}");

            Console.WriteLine($"Description: {Description}");

            Console.WriteLine($"Weight: {Weight} KG");

            Console.WriteLine($"Delivery Fee: {DeliveryFee} EGP");

            Console.WriteLine(
                $"Destination: {Destination.GetFullAddress()}");

            Console.WriteLine(
                $"Estimated Cost: {EstimatedCost} EGP");
        }

        #endregion
    }

    #endregion


    #region Question 5 - DeliveryCenter Struct

    public struct DeliveryCenter
    {
        #region Fields

        private Shipment[] _shipments;

        #endregion

        #region Constructor

        public DeliveryCenter()
        {
            _shipments = new Shipment[10];
        }

        #endregion

        #region Methods

        public bool AddShipment(Shipment shipment)
        {
            if (_shipments == null)
            {
                _shipments = new Shipment[10];
            }

            if (string.IsNullOrWhiteSpace(shipment.TrackingCode))
            {
                return false;
            }

            for (int i = 0; i < _shipments.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(
                    _shipments[i].TrackingCode))
                {
                    _shipments[i] = shipment;

                    return true;
                }
            }

            return false;
        }

        #endregion

        #region Indexers

        // Integer Indexer - Not Implemented
        // String Indexer - Not Implemented

        #endregion
    }

    #endregion


    #region Question 6 - Main Program

    internal class Program
    {
        static void Main(string[] args)
        {
            #region Create DeliveryCenter

            DeliveryCenter center = new DeliveryCenter();

            #endregion


            #region Read Three Shipments

            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine(
                    $"\nEnter Shipment {i + 1} Data");

                string trackingCode;
                string description;
                double weight;
                decimal deliveryFee;
                string city;
                string street;
                int buildingNumber;

                bool isValid;


                #region TrackingCode

                do
                {
                    Console.Write("Tracking Code: ");

                    trackingCode = Console.ReadLine() ?? "";

                } while (string.IsNullOrWhiteSpace(trackingCode));

                #endregion


                #region Description

                do
                {
                    Console.Write("Description: ");

                    description = Console.ReadLine() ?? "";

                } while (string.IsNullOrWhiteSpace(description));

                #endregion


                #region Weight

                do
                {
                    Console.Write("Weight: ");

                    isValid = double.TryParse(
                        Console.ReadLine(), out weight);

                } while (!isValid || !(weight > 0)
                                  || double.IsInfinity(weight));

                #endregion


                #region DeliveryFee

                do
                {
                    Console.Write("Delivery Fee: ");

                    isValid = decimal.TryParse(
                        Console.ReadLine(), out deliveryFee);

                } while (!isValid || deliveryFee <= 0);

                #endregion


                #region City

                do
                {
                    Console.Write("City: ");

                    city = Console.ReadLine() ?? "";

                } while (string.IsNullOrWhiteSpace(city));

                #endregion


                #region Street

                do
                {
                    Console.Write("Street: ");

                    street = Console.ReadLine() ?? "";

                } while (string.IsNullOrWhiteSpace(street));

                #endregion


                #region BuildingNumber

                do
                {
                    Console.Write("Building Number: ");

                    isValid = int.TryParse(
                        Console.ReadLine(), out buildingNumber);

                } while (!isValid || buildingNumber <= 0);

                #endregion


                #region Create DeliveryAddress

                DeliveryAddress address = new DeliveryAddress(
                    city,
                    street,
                    buildingNumber
                );

                #endregion


                #region Create Shipment

                Shipment shipment = new Shipment(
                    trackingCode,
                    description,
                    weight,
                    deliveryFee,
                    address
                );

                #endregion


                #region Add Shipment

                if (center.AddShipment(shipment))
                {
                    Console.WriteLine(
                        "\nShipment added successfully.");

                    shipment.PrintShipment();
                }
                else
                {
                    Console.WriteLine(
                        "Shipment could not be added.");
                }

                #endregion
            }

            #endregion


            #region Printing and Searching Using Indexers

            // Print shipments using Integer Indexer - Skipped

            // Search using String Indexer - Skipped

            #endregion


            #region Struct Copy Test

            Console.WriteLine("\n--- Struct Copy Test ---");

            DeliveryAddress originalAddress =
                new DeliveryAddress("Cairo", "Tahrir Street", 15);

            DeliveryAddress copiedAddress = originalAddress;

            copiedAddress.Street = "Makram Ebeid Street";
            copiedAddress.BuildingNumber = 20;

            Console.WriteLine(
                $"Original Address: {originalAddress.GetFullAddress()}");

            Console.WriteLine(
                $"Copied Address: {copiedAddress.GetFullAddress()}");

            #endregion
        }
    }

    #endregion

    #endregion
}