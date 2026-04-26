namespace ConditionStructure.model;

public class Insurance
{
    private String InsuranceId;
    private String LicensePlate;
    private DateTime EstablishedDate;
    private int InsurancePeriod;
    private double InsuranceFee;
    private String InsuranceOwner;
    
    public Insurance(String insuranceId, String licensePlate, DateTime establishedDate, int insurancePeriod, double insuranceFee, String insuranceOwner)
    {
        InsuranceId = insuranceId;
        LicensePlate = licensePlate;
        EstablishedDate = establishedDate;
        InsurancePeriod = insurancePeriod;
        InsuranceFee = insuranceFee;
        InsuranceOwner = insuranceOwner;
    }

    public string InsuranceId1
    {
        get => InsuranceId;
        set => InsuranceId = value ?? throw new ArgumentNullException(nameof(value));
    }

    public string LicensePlate1
    {
        get => LicensePlate;
        set => LicensePlate = value ?? throw new ArgumentNullException(nameof(value));
    }

    public DateTime EstablishedDate1
    {
        get => EstablishedDate;
        set => EstablishedDate = value;
    }

    public int InsurancePeriod1
    {
        get => InsurancePeriod;
        set => InsurancePeriod = value;
    }

    public double InsuranceFee1
    {
        get => InsuranceFee;
        set => InsuranceFee = value;
    }

    public string InsuranceOwner1
    {
        get => InsuranceOwner;
        set => InsuranceOwner = value ?? throw new ArgumentNullException(nameof(value));
    }

    public override string ToString()
    {
        return $"{InsuranceId},{LicensePlate},{EstablishedDate},{InsurancePeriod},{InsuranceFee},{InsuranceOwner}";
    }
}