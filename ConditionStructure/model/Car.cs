using System.Runtime.InteropServices.JavaScript;

namespace ConditionStructure.model;

public class Car
{
    private String licensePlate;
    private String carOwner;
    private String phoneNumber;
    private String carBrand;
    private double value;
    private DateTime registrationDate;
    private String placeOfRegistration;
    private int numberOfSeats;
    
    public Car(String licensePlate, String carOwner, String phoneNumber, String carBrand, double value, DateTime registrationDate, String placeOfRegistration, int numberOfSeats)
    {
        this.licensePlate = licensePlate;
        this.carOwner = carOwner;
        this.phoneNumber = phoneNumber;
        this.carBrand = carBrand;
        this.value = value;
        this.registrationDate = registrationDate;
        this.placeOfRegistration = placeOfRegistration;
        this.numberOfSeats = numberOfSeats;
    }

    public String LicensePlate
    {
        get { return licensePlate; }
        set { licensePlate = value; }
    }
    public String CarOwner
    {
        get { return carOwner; }
        set { carOwner = value; }
    }
    public String PhoneNumber
    {
        get { return phoneNumber; }
        set { phoneNumber = value; }
    }
    public String CarBrand
    {
        get { return carBrand; }
        set { carBrand = value; }
    }
    public double Value
    {
        get { return value; }
        set { value = value; }
    }
    public DateTime RegistrationDate
    {
        get { return registrationDate; }
        set { registrationDate = value; }
    }
    public String PlaceOfRegistration
    {
        get { return placeOfRegistration; }
        set { placeOfRegistration = value; }
    }
    public int NumberOfSeats
    {
        get { return numberOfSeats; }
        set { numberOfSeats = value; }
    }

    public override string ToString()
    {
        return $"LicensePlate: {LicensePlate}, CarOwner: {CarOwner}, PhoneNumber: {PhoneNumber}, CarBrand: {CarBrand}, Value: {Value}, RegistrationDate: {RegistrationDate}, PlaceOfRegistration: {PlaceOfRegistration}, NumberOfSeats: {NumberOfSeats}";
    }
}