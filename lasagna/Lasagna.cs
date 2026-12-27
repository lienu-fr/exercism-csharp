class Lasagna
{
    // TODO: define the 'ExpectedMinutesInOven()' method
    public int ExpectedMinutesInOven()
    {
        return 40;  
    }

    // TODO: define the 'RemainingMinutesInOven()' method
    public int RemainingMinutesInOven(int spentMinutes)
    {
        return ExpectedMinutesInOven() - spentMinutes;
    }
    

    // TODO: define the 'PreparationTimeInMinutes()' method
    public int PreparationTimeInMinutes(int layerNumbers)
    {
        return layerNumbers * 2;
    }

    // TODO: define the 'ElapsedTimeInMinutes()' method
    public int ElapsedTimeInMinutes(int layerNumbers, int spentMinutes)
    {
        return PreparationTimeInMinutes(layerNumbers) + spentMinutes;
    }
}
