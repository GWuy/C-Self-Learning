using System.Numerics;
using ConditionStructure.model;
using ConditionStructure.utils;

namespace ConditionStructure.service;

public class CarService
{
    private Inputter Inputter = new Inputter();

    private List<Car> Cars = new List<Car>();

    private Provinces Provinces = new Provinces();

    public void AddCar()
    {
        String licensePlate;
        String carOwner;
        String phoneNumber;
        String carBrand;
        double value;
        DateTime registrationDate;
        String placeOfRegistration;
        int numberOfSeats;

        //nhập biển số xe
        while (true)
        {
            licensePlate = Inputter.InputStringAndLoop("Enter license plate: ", Validation.LICENSE_PLATE_PATTERN,
                "Invalid license plate format. Please try again.");
            bool isDuplicated = IsDuplicatedLicensePlate(licensePlate);
            if (isDuplicated)
            {
                Console.WriteLine("License plate already exists. Please enter a different license plate.");
                continue;
            }

            break;
        }

        //nhập tên chủ xe
        while (true)
        {
            carOwner = Inputter.InputStringAndLoop("Enter car owner: ", "[A-Za-z ]+",
                "Invalid car owner name. Please try again.");
            if (carOwner.Length < 2 || carOwner.Length > 24)
            {
                Console.WriteLine("Length must be between 2 and 25 characters.");
                continue;
            }

            break;
        }

        //nhập số điện thoai
        while (true)
        {
            phoneNumber = Inputter.InputStringAndLoop("Enter phone number: ", Validation.PHONE_NUMBER_PATTERN,
                "Invalid phone number format. Please try again.");
            if (phoneNumber == "")
            {
                Console.WriteLine("Phone number cannot be empty.");
                continue;
            }

            break;
        }

        //nập hãng xe
        while (true)
        {
            carBrand = Inputter.InputStringAndLoop("Enter car brand: ", "[A-Za-z ]+",
                "Invalid car brand name. Please try again.");
            if (carBrand.Length < 5 || carBrand.Length > 12)
            {
                Console.WriteLine("Length must be between 5 and 12 characters.");
                continue;
            }

            break;
        }

        //nhập giá xe
        value = Inputter.InputIntAndLoop("Enter car value: ", 999, int.MaxValue,
            "Invalid car value. Please enter a value between 100 million and 1 billion.");

        //nhập ngày đăng ký
        registrationDate = Inputter.InputDateAndLoop("Enter registration date: ",
            "Invalid date format. Please enter a valid date.");

        //nhập nơi đăng ký
        placeOfRegistration = Provinces.GetProvinces(licensePlate.Substring(2, 1));

        //nhập số ghế
        numberOfSeats = Inputter.InputIntAndLoop("Enter number of seats: ", 4, 36,
            "Invalid number of seats. Please enter a value between 4 and 36.");

        Cars.Add(new Car(licensePlate, carOwner, phoneNumber, carBrand, value, registrationDate, placeOfRegistration,
            numberOfSeats));

        if (Cars.Exists(car1 => car1.LicensePlate == licensePlate))
        {
            Console.WriteLine("Car added successfully.");
        }
        else
        {
            Console.WriteLine("Failed to add car.");
        }

    }

    public void UpdateCar()
    {
        String confirmation;
        do
        {
            string licensePlate = Inputter.InputStringAndLoop(
                "Enter license plate to update: ",
                Validation.LICENSE_PLATE_PATTERN,
                "Invalid license plate format. Please try again."
            );

            Car car = FindCarByLicensePlate(licensePlate);

            if (car == null)
            {
                Console.WriteLine($"Car with license plate {licensePlate} not found.");
                return;
            }

            Console.WriteLine("Press ENTER to keep old value.\n");

            // String fields
            car.CarOwner = Inputter.InputOptionalWithValidation(
                "Enter car owner",
                car.CarOwner,
                "[A-Za-z ]+",
                2, 24,
                "Invalid name. Must be 2-24 characters."
            );

            car.PhoneNumber = Inputter.InputOptionalWithPattern(
                "Enter phone number",
                car.PhoneNumber,
                Validation.PHONE_NUMBER_PATTERN,
                "Invalid phone number."
            );

            car.CarBrand = Inputter.InputOptionalWithValidation(
                "Enter car brand",
                car.CarBrand,
                "[A-Za-z ]+",
                5, 12,
                "Invalid brand. Must be 5-12 characters."
            );

            // Number
            car.Value = Inputter.InputOptionalDouble(
                "Enter car value",
                car.Value,
                999, double.MaxValue,
                "Invalid value."
            );

            // Date
            car.RegistrationDate = Inputter.InputOptionalDate(
                "Enter registration date",
                car.RegistrationDate,
                "Invalid date."
            );

            // Province (auto from plate → usually keep)
            car.PlaceOfRegistration = Provinces.GetProvinces(licensePlate.Substring(2, 1));

            // Seats
            car.NumberOfSeats = Inputter.InputOptionalInt(
                "Enter number of seats",
                car.NumberOfSeats,
                4, 36,
                "Invalid seats (4-36)."
            );

            Console.WriteLine("Car updated successfully.");
            confirmation = Inputter.InputStringAndLoop(
                "Do you want to update another car? (Y/N): ",
                "^[YyNn]$",
                "Invalid input. Please enter Y or N."
            );
        } while (confirmation.Equals("Y", StringComparison.OrdinalIgnoreCase));
    }
    
    public void PrintCars()
    {
        foreach (Car car in Cars)
        {
            Console.WriteLine(car.ToString());
        }
    }
    
    private bool IsDuplicatedLicensePlate(String licensePlate)
    {
        return Cars.Any(car => car.LicensePlate == licensePlate);
    }

    public void ShowCarInformationByLicensePlate()
    {
        String licensePlate = Inputter.InputStringAndLoop(
            "Enter license plate to search: ",
            Validation.LICENSE_PLATE_PATTERN,
            "Invalid license plate format. Please try again."
        );
        
        Car car = FindCarByLicensePlate(licensePlate);

        if (car == null)
        {
            Console.WriteLine("This vehicle has not registered yet.");
            return;
        }
        
        Console.WriteLine(CarInfoFormat(car));
    }
    
    private Car FindCarByLicensePlate(string licensePlate)
    {
        return Cars.FirstOrDefault(car => 
            string.Equals(car.LicensePlate, licensePlate, StringComparison.OrdinalIgnoreCase));
    }
    
    private String CarInfoFormat(Car car)
    {
        return $"-----------------------------------------------------\n" +
                        $"License plate    : {car.LicensePlate}\n" +
                        $"Owner            : {car.CarOwner}\n" +
                        $"Phone number     : {car.PhoneNumber}\n" +
                        $"Brand            : {car.CarBrand}\n" +
                        $"Value            : {car.Value}\n" +
                        $"Number of seats  : {car.NumberOfSeats}\n" +
                        $"Registration date: {car.RegistrationDate}\n" +
                        $"-----------------------------------------------------\n";
    }

    public void DeleteCarInfo()
    {
        String licensePlate = Inputter.InputStringAndLoop(
            "Enter license plate to search: ",
            Validation.LICENSE_PLATE_PATTERN,
            "Invalid license plate format. Please try again."
        );
        
        Car car = FindCarByLicensePlate(licensePlate);

        if (car == null)
        {
            Console.WriteLine("This vehicle has not registered yet.");
            return;
        }
        
        Console.WriteLine(CarInfoFormat(car));
        Console.Write("Are you sure you want to delete this registration? (Y/N): ");
        String confirmation = Console.ReadLine();
        
        if (confirmation.Equals("Y", StringComparison.OrdinalIgnoreCase))
        {
            Cars.Remove(car);
            Console.WriteLine("The registration has been successfully deleted.");
        }
        else
        {
            Console.WriteLine("Car deletion cancelled.");
        }
    }
}